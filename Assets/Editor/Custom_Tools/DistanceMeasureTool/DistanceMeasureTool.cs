using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class DistanceMeasureTool : EditorWindow
{
    //===Enums===
    private enum MeasureMode { Point, Vertex, Center, CircleCenter, ColliderPoint }
    private enum PointMeasureMode { PerPoint, AllPoints }
    private enum DisplayMode { ShowWorldCoordinates, ShowDeltaBetweenPoints }

    //===Settings===
    [Range(2, 3)]
    [SerializeField] private int numberOfPoints = 3;
    [SerializeField] private PointMeasureMode chosenMeasureMode = PointMeasureMode.PerPoint;
    [SerializeField] private MeasureMode globalMeasureMode = MeasureMode.Point;
    [SerializeField] private DisplayMode displayMode = DisplayMode.ShowWorldCoordinates;

    //===UI + Visuals===
    [SerializeField] private Color lineColor = Color.magenta;
    [SerializeField] private float lineSize = 1f;
    [SerializeField] private Color sphereColor = Color.white;
    [SerializeField] private float sphereSize = 2f;
    [SerializeField] private Color textColorX = Color.red;
    [SerializeField] private Color textColorY = Color.green;
    [SerializeField] private Color textColorZ = Color.blue;
    [SerializeField] private int textSize = 14;

    //===Behavior===
    [SerializeField] private bool isEnabled = true;

    //===Hotkeys===
    private enum SelectionKey { Alt, CapsLock, Windows, Control, Shift }
    private SelectionKey selectionKey = SelectionKey.Control;

    private enum EnableKey { Tab, U }
    private EnableKey enableKey = EnableKey.Tab;

    private enum ClearKey { Esc, OneKey, TwoKey }
    private ClearKey clearKey = ClearKey.Esc;

    private enum IterateMode { Space, B }
    private IterateMode iterateKey = IterateMode.Space;

    //private KeyCode selectionKeyCode = KeyCode.LeftControl;  
    private KeyCode enableKeyCode = KeyCode.Tab;
    private KeyCode clearKeyCode = KeyCode.Escape;
    private KeyCode iterateKeyCode = KeyCode.Space;

    //===List Point Tracking==
    [SerializeField] private List<MeasureMode> listMeasureMode = new List<MeasureMode> { MeasureMode.Point, MeasureMode.Point, MeasureMode.Point };

    //===Tracker===
    private int currentPointIndex = 0;

    //===Hover Highlight
    private Material highlightMat;
    private Mesh hoveredMesh;
    private Transform hoveredTransform;
    private Vector3 hoveredVertexWorld;
    private static bool hasHoveredVertex;
    private static bool showHovering;
    private Vector2 scrolling;


    static Mesh highlightSphere;
    //static Material highlightMat;
    static readonly Matrix4x4[] glowMatrices = new Matrix4x4[3];



    [Serializable]
    private class MeasurePoint
    {
        //===Basic Measure Point Variables===
        public bool active;
        public Vector3 position;
        public string selectedFilePath;
        public GameObject selectedGameObject;

        //===3 Clicks for Circle Mode===
        public int circleClickCount = 0;
        public Vector3[] circlePoints = new Vector3[3];
    }

    private readonly List<MeasurePoint> points = new List<MeasurePoint>(3)
    {
        new MeasurePoint(), new MeasurePoint(), new MeasurePoint()
    };

    //===Saving Preference===
    private const string PREFS_KEY = "DistanceMeasureTool_Settings";

    [Serializable]
    private class SaveSettings
    {
        public int numberOfPoints;
        public int chosenMeasureMode;
        public int globalMode;
        public int displayMode;

        public bool isEnabled;

        public Color lineColor;
        public float lineSize;
        public Color sphereColor;
        public float sphereSize;
        public Color textColorX;
        public Color textColorY;
        public Color textColorZ;
        public int textSize;

        public SelectionKey selectionKey;
        public EnableKey enableKey;
        public ClearKey clearLastKey;
        public IterateMode iterateModeKey;
    }

    //===Menu===
    [MenuItem("Tools/Basic/Bechtel Distance Measure Tool")]
    public static void ShowWindow()
    {
        GetWindow<DistanceMeasureTool>("Bechtel Distance Measure Tool");
    }

    //===Lifecycle===
    private void OnEnable()
    {
        LoadSettings();
        ClampConfig();

        //var shader = Shader.Find("Assets/Resources/Materials/VertexHighlightURP");
        //if (shader == null)
        //{
        //    Debug.LogError("NOT FOUND ");
        //} else
        //{
        //    Debug.Log("Shader found + " +shader.name);
        //}
        //if (highlightMat == null)
        //{
        //    highlightMat = new Material(shader);
        //    highlightMat.enableInstancing = true;
        //}

        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SaveSettings1();

        //if(highlightMat != null)
        //{
        //    DestroyImmediate(highlightMat);
        //}

        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void ClampConfig()
    {
        numberOfPoints = Mathf.Clamp(numberOfPoints, 2, 3);
        if (listMeasureMode == null)
        {
            listMeasureMode = new List<MeasureMode>();
        }

        while (listMeasureMode.Count < 3)
        {
            listMeasureMode.Add(MeasureMode.Point);
        }

        while (listMeasureMode.Count > 3)
        {
            listMeasureMode.RemoveAt(listMeasureMode.Count - 1);
        }

        currentPointIndex = Mathf.Clamp(currentPointIndex, 0, numberOfPoints - 1);
        SetKeys();
    }

    //===Set Hot-Keys===
    private void SetKeys()
    {
        // SetSelectionKey(selectionKey);
        SetEnableKey(enableKey);
        SetIterateKey(iterateKey);
        SetClearKey(clearKey);
    }

    //private void SetSelectionKey(SelectionKey key)
    //{
    //    if (key==SelectionKey.Control)
    //    {
    //        selectionKeyCode = KeyCode.LeftControl;
    //    } else if (key ==SelectionKey.Shift)
    //    {
    //        selectionKeyCode = KeyCode.LeftShift;
    //    } else if (key ==SelectionKey.CapsLock)
    //    {
    //        selectionKeyCode = KeyCode.CapsLock;
    //    } else if (key == SelectionKey.Alt)
    //    {
    //        selectionKeyCode = KeyCode.LeftAlt;
    //    } else if (key ==SelectionKey.Windows)
    //    {
    //        selectionKeyCode = KeyCode.LeftMeta;
    //    }
    //}

    private void SetIterateKey(IterateMode key)
    {
        if (key == IterateMode.Space)
        {
            iterateKeyCode = KeyCode.Space;
        }
        else if (key == IterateMode.B)
        {
            iterateKeyCode = KeyCode.B;
        }
        else
        {
            Debug.Log("Iterate Key not set up correctly");
        }
    }

    private void SetEnableKey(EnableKey key)
    {
        if (key == EnableKey.Tab)
        {
            enableKeyCode = KeyCode.Tab;
        }
        else if (key == EnableKey.U)
        {
            enableKeyCode = KeyCode.U;
        }
        else
        {
            Debug.Log("Enable Key not set up correctly");
        }
    }

    private void SetClearKey(ClearKey key)
    {
        if (key == ClearKey.Esc)
        {
            clearKeyCode = KeyCode.Escape;
        }
        else if (key == ClearKey.OneKey)
        {
            clearKeyCode = KeyCode.Alpha1;
        }
        else if (key == ClearKey.TwoKey)
        {
            clearKeyCode = KeyCode.Alpha2;
        }
        else
        {
            Debug.Log("Clear Key not set up correctly");
        }
    }

    //===GUI===
    private void OnGUI()
    {
        GUILayout.Label("Distance Measure Tool", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();

        isEnabled = EditorGUILayout.Toggle("Enabled", isEnabled);

        numberOfPoints = EditorGUILayout.IntSlider("Number of Points", numberOfPoints, 2, 3);

        chosenMeasureMode = (PointMeasureMode)EditorGUILayout.EnumPopup("Mode Choice", chosenMeasureMode);
        if (chosenMeasureMode == PointMeasureMode.AllPoints)
        {
            globalMeasureMode = (MeasureMode)EditorGUILayout.EnumPopup("Measure Mode", globalMeasureMode);
        }
        else
        {
            for (int i = 0; i < numberOfPoints; i++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"Point #{i + 1}");
                listMeasureMode[i] = (MeasureMode)EditorGUILayout.EnumPopup(listMeasureMode[i]);
                EditorGUILayout.EndHorizontal();
            }
        }

        showHovering = EditorGUILayout.Toggle("Show Vertex Hovering",  showHovering);

        displayMode = (DisplayMode)EditorGUILayout.EnumPopup("Label Type", displayMode);

        lineColor = EditorGUILayout.ColorField("Line Color", lineColor);
        lineSize = EditorGUILayout.FloatField("Line Size", lineSize);
        sphereColor = EditorGUILayout.ColorField("Point Color", sphereColor);
        sphereSize = EditorGUILayout.FloatField("Point Size", sphereSize);
        textSize = EditorGUILayout.IntField("Text Size", textSize);

        GUILayout.Label("Axis Label Colors", EditorStyles.miniBoldLabel);
        textColorX = EditorGUILayout.ColorField("X Color", textColorX);
        textColorY = EditorGUILayout.ColorField("Y Color", textColorY);
        textColorZ = EditorGUILayout.ColorField("Z Color", textColorZ);

        GUILayout.Label("Hotkeys", EditorStyles.boldLabel);

        selectionKey = (SelectionKey)EditorGUILayout.EnumPopup("Selection Key", selectionKey);
        enableKey = (EnableKey)EditorGUILayout.EnumPopup("Enable Key", enableKey);
        clearKey = (ClearKey)EditorGUILayout.EnumPopup("Clear Last Point Key", clearKey);
        iterateKey = (IterateMode)EditorGUILayout.EnumPopup("Iterate Measure Mode Key", iterateKey);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Copy To Clipboard")) CopyAllToClipboard();
        if (GUILayout.Button("Clear All")) ClearAll();
        //if (GUILayout.Button("Prev")) { currentPointIndex = (currentPointIndex - 1 + numberOfPoints) % numberOfPoints; }
        //if (GUILayout.Button("Next")) { currentPointIndex = (currentPointIndex + 1) % numberOfPoints; }
        EditorGUILayout.EndHorizontal();

        if (EditorGUI.EndChangeCheck())
        {
            ClampConfig();
            SaveSettings1();
            SetKeys();
            Repaint();
            SceneView.RepaintAll();
        }

        DrawResultsPanel();
    }

    private void DrawResultsPanel()
    {
        GUILayout.Label("Results", EditorStyles.boldLabel);
        
        scrolling = EditorGUILayout.BeginScrollView(scrolling);
        var checker = TryGetFirstActive(out var refIdx);
        var haveRef = (displayMode == DisplayMode.ShowDeltaBetweenPoints) && checker;
        var refPos = haveRef ? points[refIdx].position : Vector3.zero;

        //===Points Data
        for (int i = 0; i < 3; i++)
        {
            if (i >= numberOfPoints)
            {
                break;
            }

            var s = points[i];

            GUILayout.BeginVertical("box");
            GUILayout.Label($"Point #{i + 1}: {(s.active ? "Active" : "Inactive")}", EditorStyles.miniBoldLabel);
            if (s.active)
            {
                DrawColoredVector3(displayMode == DisplayMode.ShowWorldCoordinates ? s.position : (s.position - refPos));
                if (s.selectedGameObject != null)
                {
                    GUILayout.Label($"Game Object: {s.selectedGameObject.name}", EditorStyles.miniLabel);
                    GUILayout.Label($"filepath:   {s.selectedFilePath}", EditorStyles.miniLabel);
                }
            }
            GUILayout.EndVertical();
        }

        //===Distances
        GUILayout.BeginVertical("box");
        GUILayout.Label("Pairwise Distances", EditorStyles.miniBoldLabel);
        for (int i = 0; i < numberOfPoints; i++)
        {
            if (!points[i].active) continue;
            for (int j = i + 1; j < numberOfPoints; j++)
            {
                if (!points[j].active) continue;
                float d = Vector3.Distance(points[i].position, points[j].position);
                GUILayout.Label($"d#{i + 1}-{j + 1}: {d:F6}", EditorStyles.miniLabel);
            }
        }
        GUILayout.EndVertical();
        EditorGUILayout.EndScrollView();
    }

    private void DrawColoredVector3(Vector3 v)
    {
        var xStyle = new GUIStyle(EditorStyles.label); xStyle.normal.textColor = textColorX; xStyle.margin = new RectOffset(0, 0, 0, 0); xStyle.stretchWidth = false; xStyle.border = new RectOffset(0,0,0, 0);
        var yStyle = new GUIStyle(EditorStyles.label); yStyle.normal.textColor = textColorY; yStyle.margin = new RectOffset(0, 0, 0, 0); yStyle.stretchWidth = false; yStyle.border = new RectOffset(0, 0, 0, 0);
        var zStyle = new GUIStyle(EditorStyles.label); zStyle.normal.textColor = textColorZ; zStyle.margin = new RectOffset(0, 0, 0, 0); zStyle.stretchWidth = false; zStyle.border = new RectOffset(0, 0, 0, 0);
        var buttonStyle = new GUIStyle(EditorStyles.miniButton);  buttonStyle.stretchWidth = false; buttonStyle.margin = new RectOffset(0, 0, 0, 0); buttonStyle.border = new RectOffset(0, 0, 0, 0);

        xStyle.padding = new RectOffset(0, 0, 0, 0);
        yStyle.padding = new RectOffset(0, 0, 0, 0);
        zStyle.padding = new RectOffset(0,0,0,0);
        //buttonStyle.padding = new RectOffset(0,0,0,0);

        //GUILayout[] options = { GUILayout.MaxWidth = 50f }; 

        GUILayout.BeginHorizontal(GUIStyle.none, GUILayout.ExpandWidth(true));

        GUILayout.BeginVertical();
        GUILayout.Label($"X:{v.x:F6}", xStyle);
        if(GUILayout.Button("Copy", buttonStyle))
        {
            EditorGUIUtility.systemCopyBuffer = v.x.ToString();
        }
        GUILayout.EndVertical();
        //GUILayout.Space(0);

        GUILayout.BeginVertical();
        GUILayout.Label($"Y:{v.y:F6}", yStyle);
        if (GUILayout.Button("Copy", buttonStyle))
        {
            EditorGUIUtility.systemCopyBuffer = v.y.ToString();
        }
        GUILayout.EndVertical();
        //GUILayout.Space(0);

        GUILayout.BeginVertical();
        GUILayout.Label($"Z:{v.z:F6}", zStyle);
        if (GUILayout.Button("Copy", buttonStyle))
        {
            EditorGUIUtility.systemCopyBuffer = v.z.ToString();
        }
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
    }

    private void Hovering(Event e, SceneView sceneView)
    {
        if (isEnabled && e.type == EventType.MouseMove && showHovering)
        {
            //Ray r = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            //if (Physics.Raycast(r, out var hit))
            //{
            //    hover = hit.point;
            //    hasHoveredVertex = true;
            //    SceneView.RepaintAll();
            //}
            var mode = (chosenMeasureMode == PointMeasureMode.AllPoints) ? globalMeasureMode : listMeasureMode[currentPointIndex];

            if (mode == MeasureMode.CircleCenter || mode == MeasureMode.Vertex)
            {
                var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
                var picked = HandleUtility.PickGameObject(e.mousePosition, true);
                if (picked != null && TryHitPickedMesh(picked, ray, out Vector3 hit, out MeshFilter mf))
                {
                    hoveredMesh = mf.sharedMesh;
                    hoveredTransform = mf.transform;
                    hoveredVertexWorld = FindNearestVertexWorld(mf, hit);
                   // Debug.Log("hit is " + hit);
                    hasHoveredVertex = true;
                }
            }








            //var pickedGO = HandleUtility.PickGameObject(e.mousePosition, false);
            //Transform[] search = new Transform[1];
            //search[0]=pickedGO.transform;


            //hasHoveredVertex = HandleUtility.FindNearestVertex(e.mousePosition, search, out hoveredVertexWorld);
            //Debug.Log("has hover vertex is " + hasHoveredVertex);
            //Debug.Log("event type is " + e.type);
          
            
                //if (hasHoveredVertex && e.type == EventType.Repaint)
                //{
                //   // Debug.Log("sphere");
                //    Handles.color = Color.yellow;
                //    Handles.SphereHandleCap(0, hoveredVertexWorld, Quaternion.identity, HandleUtility.GetHandleSize(hoveredVertexWorld) * 0.1f, EventType.Repaint);





                //    //   // DrawMeasurementGlows(sceneView);
                //    //    //highlightMat.SetColor("_Color", Color.yellow);
                //    //    //highlightMat.SetFloat("_Radius", 0.05f);                 
                //    //    //highlightMat.SetVector("_HoverPos", hoveredVertexWorld);

                //    //    //highlightMat.SetPass(0);
                //    //    //Graphics.DrawMeshNow(hoveredMesh, hoveredTransform.localToWorldMatrix);
                //}
            

        }

        //if (isEnabled && e.type == EventType.MouseMove)
        //{
        //    Debug.Log("(1)");
        //    Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        //    GameObject picked = HandleUtility.PickGameObject(e.mousePosition, true);
        //    if (picked != null && TryHitPickedMesh(picked, ray, out Vector3 hit, out MeshFilter mf))
        //    {
        //        Debug.Log("(2)");
        //        hoveredMesh = mf.sharedMesh;
        //        hoveredTransform = mf.transform;
        //        hoveredVertexWorld = FindNearestVertexWorld(mf, hit);
        //        Debug.Log("hovered vertex world top:  " + hoveredVertexWorld);
        //        hasHoveredVertex = true;
        //        SceneView.RepaintAll();
        //    }

        //}
        // Debug.Log("has hover vertex is " + hasHoveredVertex);
        // Debug.Log("event type is " + e.type);
        if (hasHoveredVertex && e.type == EventType.Repaint)
        {
            //Debug.Log("sphere");
            Handles.color = Color.yellow;
            Handles.SphereHandleCap(0, hoveredVertexWorld, Quaternion.identity, HandleUtility.GetHandleSize(hoveredVertexWorld) * 0.1f, EventType.Repaint);
            //   // DrawMeasurementGlows(sceneView);
            //    //highlightMat.SetColor("_Color", Color.yellow);
            //    //highlightMat.SetFloat("_Radius", 0.05f);                 
            //    //highlightMat.SetVector("_HoverPos", hoveredVertexWorld);

            //    //highlightMat.SetPass(0);
            //    //Graphics.DrawMeshNow(hoveredMesh, hoveredTransform.localToWorldMatrix);
        }


    }

    //void EnsureHighlightResources()
    //{
    //    if (highlightSphere == null)
    //        highlightSphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");

    //    if (highlightMat == null)
    //    {
    //        Shader s = Shader.Find("Hidden/Editor/VertexHighlightURP");
    //        if (s)
    //            highlightMat = new Material(s) { hideFlags = HideFlags.HideAndDontSave };
    //    }
    //}

    //void DrawMeasurementGlows(SceneView sv)
    //{
    //    if (highlightMat == null || highlightSphere == null)
    //        EnsureHighlightResources();

    //    // Nothing to draw?
    //    //if (measurePoints == null || measurePoints.Count == 0)
    //    //    return;

    //    // Clamp to 3 measurement points
    //    int count = Mathf.Min(points.Count, 3);
    //    for (int i = 0; i < count; i++)
    //    {
    //        Vector3 pos = points[i].position;
    //        float handleSize = HandleUtility.GetHandleSize(pos) * 0.2f;
    //        glowMatrices[i] = Matrix4x4.TRS(pos, Quaternion.identity, Vector3.one * handleSize);
    //    }

    //    // Push uniforms once for all instances
    //    highlightMat.SetColor("_Color", new Color(1f, 0.9f, 0.1f, 1f));
    //    highlightMat.SetFloat("_Radius", 0.6f);
    //    highlightMat.SetVector("_HoverPos", Vector4.zero);

    //    // Draw all points in one GPU call
    //    Graphics.DrawMeshInstanced(highlightSphere, 0, highlightMat, glowMatrices, count,
    //        null, ShadowCastingMode.Off, false, 0, null, LightProbeUsage.Off);
    //}


    //===Scene View===
    private void OnSceneGUI(SceneView sceneView)
    {
        var e = Event.current;

        Hovering(e, sceneView);

        //===Hovering
        //hasHoveredVertex = false;

        //if (isEnabled && e.type == EventType.MouseMove)
        //{
        //   Debug.Log("(1)");
        //    Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        //    GameObject picked = HandleUtility.PickGameObject(e.mousePosition, true);
        //    if (picked != null && TryHitPickedMesh(picked, ray, out Vector3 hit, out MeshFilter mf))
        //    {
        //       Debug.Log("(2)");
        //        hoveredMesh = mf.sharedMesh;
        //        hoveredTransform = mf.transform;
        //        hoveredVertexWorld = FindNearestVertexWorld(mf, hit);
        //       Debug.Log("hovered vertex world top:  " +  hoveredVertexWorld);
        //        hasHoveredVertex = true;
        //        SceneView.RepaintAll();
        //    }

        //    Debug.Log("hashovered vertex is " + hasHoveredVertex);
        //    Debug.Log("EventType is " + e.type);
        //    if (hasHoveredVertex && /*highlightMat != null && hoveredMesh != null && hoveredTransform != null*/e.type==EventType.Repaint)
        //    {
        //        Debug.Log("pre-sphere");
        //        Handles.color = Color.yellow;
        //        Handles.SphereHandleCap(0, hoveredVertexWorld, Quaternion.identity, HandleUtility.GetHandleSize(hoveredVertexWorld) * 0.1f, EventType.Repaint);
        //        Debug.Log("post-sphere");

        //        highlightMat.SetColor("_Color", Color.red);
        //        highlightMat.SetFloat("_Radius", 3000f);
        //        highlightMat.SetVector("_HoverPos", hoveredVertexWorld);

        //        float baseRadius = 0.025f;
        //        float pulse = Mathf.Sin((float)EditorApplication.timeSinceStartup * 5f) * 0.005f;
        //        highlightMat.SetFloat("_Radius", baseRadius + pulse);

        //        highlightMat.SetPass(0);
        //       // Debug.Log("draw mesh");
        //        highlightMat.SetInt("_ZWrite", 0);
        //        highlightMat.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.LessEqual);
        //        Graphics.DrawMeshNow(hoveredMesh, hoveredTransform.localToWorldMatrix);
        //       // Debug.Log("transform is : " + hoveredTransform.localToWorldMatrix);

               
        //    }
        //}
        //

        if (e.type == EventType.KeyDown)
        {
            if (e.keyCode == enableKeyCode)
            {
                isEnabled = !isEnabled;
                SaveSettings1();
                e.Use();
                Repaint();
                return;
            }
            if (e.keyCode == clearKeyCode)
            {
                ClearLastActivePoint();
                e.Use();
                return;
            }
            if (e.keyCode == iterateKeyCode)
            {
                CycleMode();
                e.Use();
                Repaint();
                return;
            }
        }

        if (e.type == EventType.MouseDown && e.button == 0 && isEnabled)
        {
            if (IsSelectionKeyHeld(e))
            {
                var vertexPick = HandleUtility.FindNearestVertex(e.mousePosition, out var foundVertex, out var circleGO);
                var picked = HandleUtility.PickGameObject(e.mousePosition, true);
                if (picked != null)
                {
                    var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

                    var slot = points[currentPointIndex];
                    var mode = (chosenMeasureMode == PointMeasureMode.AllPoints) ? globalMeasureMode : listMeasureMode[currentPointIndex];

                    if (TryResolveMeasurementPointOnPicked(picked, mode, ray, ref slot, vertexPick, foundVertex, circleGO))
                    {
                        points[currentPointIndex] = slot;

                        if (slot.active)
                            currentPointIndex = (currentPointIndex + 1) % numberOfPoints;

                        e.Use();
                        Repaint();
                        SceneView.RepaintAll();
                    }
                }
            }
        }


        DrawPointHandles();
        DrawAllPairwiseLines();

    }

    private bool IsSelectionKeyHeld(Event e)
    {
        switch (selectionKey)
        {
            case SelectionKey.Alt:
                if (e.alt)
                {
                    return true;
                }
                break;

            case SelectionKey.Control:
                if (e.control)
                {
                    return true;
                }
                break;

            case SelectionKey.Shift:
                if (e.shift)
                {
                    return true;
                }
                break;

            case SelectionKey.CapsLock:
                if (e.capsLock)
                {
                    return true;
                }
                break;

            case SelectionKey.Windows:
                if (e.command)
                {
                    return true;
                }
                break;
        }

        return false;
    }

    private void CycleMode()
    {
        if (chosenMeasureMode == PointMeasureMode.AllPoints)
        {
            globalMeasureMode = (MeasureMode)(((int)globalMeasureMode + 1) % Enum.GetValues(typeof(MeasureMode)).Length);
        }
        else
        {
            listMeasureMode[currentPointIndex] = (MeasureMode)(((int)listMeasureMode[currentPointIndex] + 1) % Enum.GetValues(typeof(MeasureMode)).Length);
        }
        SaveSettings1();
    }

    private void DrawPointHandles()
    {
        var labelStyle = new GUIStyle(GUI.skin.label) { fontSize = textSize };

        var checker = TryGetFirstActive(out var refIdx);
        var haveRef = (displayMode == DisplayMode.ShowDeltaBetweenPoints) && checker;
        var refPos = haveRef ? points[refIdx].position : Vector3.zero;

        for (int i = 0; i < numberOfPoints; i++)
        {
            var s = points[i];
            if (!s.active) continue;

            Handles.color = sphereColor;
            Handles.SphereHandleCap(0, s.position, Quaternion.identity, sphereSize, EventType.Repaint);

            var toShow = (displayMode == DisplayMode.ShowWorldCoordinates) ? s.position : (s.position - refPos);
            DrawAxisColoredLabel(s.position, toShow, labelStyle);


            if (points[i].active && points[i].circlePoints[2] != Vector3.zero)
            {
                var circleCenter = ComputeCircleCenter(points[i].circlePoints[0], points[i].circlePoints[1], points[i].circlePoints[2]);
                var circleNormal = Vector3.Cross((points[i].circlePoints[1] - points[i].circlePoints[0]), points[i].circlePoints[2] - points[i].circlePoints[0]).normalized;
                var circleRadius = Vector3.Distance(circleCenter, points[i].circlePoints[0]);

                if(circleCenter == s.position)
                {
                    Handles.color = new Color(1f, 0, 0, .1f);
                    Handles.DrawSolidDisc(circleCenter, circleNormal, circleRadius);
                }
            }
        }

        var cur = points[currentPointIndex];
        if (cur.circleClickCount > 0 /*&& listMeasureMode[currentPointIndex] == MeasureMode.CircleCenter*/)
        {
            Handles.color = Color.black;
            for (int j = 0; j < cur.circleClickCount; j++)
            {
                Handles.SphereHandleCap(0, cur.circlePoints[j], Quaternion.identity, sphereSize * .75f, EventType.Repaint);
            }
        }
    }

    private void DrawAxisColoredLabel(Vector3 worldPos, Vector3 v, GUIStyle baseStyle)
    {
        var yOffset = baseStyle.lineHeight * 1.05f;
        var xStyle = new GUIStyle(baseStyle); xStyle.normal.textColor = textColorX;
        var yStyle = new GUIStyle(baseStyle); yStyle.normal.textColor = textColorY;
        var zStyle = new GUIStyle(baseStyle); zStyle.normal.textColor = textColorZ;

        var up = SceneView.currentDrawingSceneView != null ? SceneView.currentDrawingSceneView.camera.transform.up : Vector3.up;
        var lineStep = HandleUtility.GetHandleSize(worldPos) * .25f;

        Handles.Label(worldPos + up * (lineStep * 2f), $"X:{v.x:F3}", xStyle);
        Handles.Label(worldPos + up * (lineStep * 1f), $"Y:{v.y:F3}", yStyle);
        Handles.Label(worldPos, $"Z:{v.z:F3}", zStyle);
    }

    private void DrawAllPairwiseLines()
    {
        Handles.color = lineColor;
        for (int i = 0; i < numberOfPoints; i++)
        {
            if (!points[i].active)
            {
                continue;
            }
            for (int j = i + 1; j < numberOfPoints; j++)
            {
                if (!points[j].active)
                {
                    continue;
                }

                Handles.DrawAAPolyLine(lineSize, points[i].position, points[j].position);

                var d = Vector3.Distance(points[i].position, points[j].position);
                var mid = (points[i].position + points[j].position) * 0.5f;
                var style = new GUIStyle(GUI.skin.label) { fontSize = textSize };
                Handles.Label(mid, $"D#{i + 1}-{j + 1}: {d:F3}", style);
            }
        }
    }

    private bool TryGetFirstActive(out int idx)
    {
        for (int i = 0; i < numberOfPoints; i++)
        {
            if (points[i].active)
            {
                idx = i;
                return true;
            }
        }
        idx = -1;
        return false;
    }

    private void ClearAll()
    {
        foreach (var s in points)
        {
            s.active = false;
            s.selectedGameObject = null;
            s.selectedFilePath = null;
            s.circleClickCount = 0;
            s.circlePoints[2] = Vector3.zero;
            s.circlePoints[1] = Vector3.zero;
            s.circlePoints[0] = Vector3.zero;
        }
        currentPointIndex = 0;
    }

    private void ClearLastActivePoint()
    {
        for (int i = numberOfPoints - 1; i >= 0; i--)
        {
            if (points[i].active)
            {
                points[i].active = false;
                points[i].selectedGameObject = null;
                points[i].selectedFilePath = null;
                points[i].circleClickCount = 0;
                points[i].circlePoints[2] = Vector3.zero;
                points[i].circlePoints[1] = Vector3.zero;
                points[i].circlePoints[0] = Vector3.zero;
                currentPointIndex = i;
                return;
            }
        }

        points[currentPointIndex].circleClickCount = 0;
    }

    //===Selected Measurement Point===
    private bool TryResolveMeasurementPointOnPicked(GameObject picked, MeasureMode mode, Ray ray, ref MeasurePoint slot, bool vertexFound, Vector3 vertex, GameObject circleGO)
    {
        if (mode == MeasureMode.CircleCenter)
        {
            if (vertexFound)
            {
                slot.circlePoints[slot.circleClickCount] = vertex;
                slot.circleClickCount++;
                slot.selectedGameObject = circleGO;
                slot.selectedFilePath = GetHierarchyPath(circleGO);

                Handles.color = sphereColor;
                Handles.SphereHandleCap(0, vertex, Quaternion.identity, sphereSize * 1.25f, EventType.Repaint);

                if (slot.circleClickCount >= 3)
                {
                    slot.position = ComputeCircleCenter(slot.circlePoints[0], slot.circlePoints[1], slot.circlePoints[2]);
                    slot.active = true;
                    slot.circleClickCount = 0;
                }

                return true;
            }

            return false;
        } else
        {
            
                points[currentPointIndex].circleClickCount = 0;
                points[currentPointIndex].circlePoints[0] = Vector3.zero;
                points[currentPointIndex].circlePoints[1] = Vector3.zero;
                points[currentPointIndex].circlePoints[2] = Vector3.zero;
            
        }

        switch (mode)
            {
                case MeasureMode.Point:
                    {
                        if (TryHitPickedMesh(picked, ray, out Vector3 p, out MeshFilter _))
                        {
                            slot.position = p;
                            slot.selectedGameObject = picked;
                            slot.selectedFilePath = GetHierarchyPath(picked);
                            slot.active = true;
                            return true;
                        }
                        if (TryHitPickedCollider(picked, ray, out p))
                        {
                            slot.position = p;
                            slot.selectedGameObject = picked;
                            slot.selectedFilePath = GetHierarchyPath(picked);
                            slot.active = true;
                            return true;
                        }
                        return false;
                    }
                case MeasureMode.Vertex:
                    {
                        if (TryHitPickedMesh(picked, ray, out Vector3 p, out MeshFilter hitMF))
                        {
                            var nearest = FindNearestVertexWorld(hitMF, p);
                            slot.position = nearest;
                            slot.selectedGameObject = picked;
                            slot.selectedFilePath = GetHierarchyPath(picked);
                            slot.active = true;
                            return true;
                        }
                        return false;
                    }
                case MeasureMode.Center:
                    {
                        var rend = picked.GetComponentInChildren<Renderer>();
                        if (rend != null)
                        {
                            slot.position = rend.bounds.center;
                            slot.selectedGameObject = picked;
                            slot.selectedFilePath = GetHierarchyPath(picked);
                            slot.active = true;
                            return true;
                        }
                        return false;
                    }
                case MeasureMode.ColliderPoint:
                    {
                        if (TryHitPickedCollider(picked, ray, out Vector3 p))
                        {
                            slot.position = p;
                            slot.selectedGameObject = picked;
                            slot.selectedFilePath = GetHierarchyPath(picked);
                            slot.active = true;
                            return true;
                        }
                        return false;
                    }
            }

        return false;
    }

    private bool TryHitPickedMesh(GameObject picked, Ray ray, out Vector3 hitPoint, out MeshFilter hitMF)
    {
        hitPoint = Vector3.zero;
        hitMF = null;

        var mfs = picked.GetComponentsInChildren<MeshFilter>(true);
        var closest = float.MaxValue;
        var best = Vector3.zero;
        MeshFilter bestMF = null;

        foreach (var mf in mfs)
        {
            if (mf == null || mf.sharedMesh == null)
            {
                continue;
            }
            var rend = mf.GetComponent<Renderer>();
            if (rend == null)
            {
                continue;
            }

            if (!IntersectAABB(ray, rend.bounds))
            {
                continue;
            }

            if (RaycastMesh(ray, mf.sharedMesh, mf.transform.localToWorldMatrix, out Vector3 p))
            {
                float t2 = (p - ray.origin).sqrMagnitude;
                if (t2 < closest)
                {
                    closest = t2;
                    best = p;
                    bestMF = mf;
                }
            }
        }

        if (bestMF != null)
        {
            hitPoint = best;
            hitMF = bestMF;
            return true;
        }
        return false;
    }

    private bool TryHitPickedCollider(GameObject picked, Ray ray, out Vector3 hitPoint)
    {
        hitPoint = Vector3.zero;

        var hits = Physics.RaycastAll(ray, Mathf.Infinity);
        var closest = float.MaxValue;
        var found = false;
        foreach (var h in hits)
        {
            if (h.collider == null)
            {
                continue;
            }
            if (!IsInHierarchy(picked.transform, h.collider.transform))
            {
                continue;
            }
            var t2 = (h.point - ray.origin).sqrMagnitude;
            if (t2 < closest)
            {
                closest = t2;
                hitPoint = h.point;
                found = true;
            }
        }
        return found;
    }

    private bool IsInHierarchy(Transform root, Transform child)
    {
        if (child == null)
        {
            return false;
        }
        var t = child;
        while (t != null)
        {
            if (t == root) return true;
            t = t.parent;
        }
        return false;
    }

    //===Mesh Math===
    private bool RaycastMesh(Ray ray, Mesh mesh, Matrix4x4 l2w, out Vector3 hitPoint)
    {
        var hasHit = false;
        hitPoint = Vector3.zero;
        var closest = float.MaxValue;

        var verts = mesh.vertices;

        for (int sm = 0; sm < mesh.subMeshCount; sm++)
        {
            var sub = mesh.GetSubMesh(sm);
            if (sub.topology != MeshTopology.Triangles) continue;

            var tris = GetSubMeshTriangles(mesh, sm);
            for (int i = 0; i < tris.Length; i += 3)
            {
                var v0 = l2w.MultiplyPoint3x4(verts[tris[i]]);
                var v1 = l2w.MultiplyPoint3x4(verts[tris[i + 1]]);
                var v2 = l2w.MultiplyPoint3x4(verts[tris[i + 2]]);

                if (RayTriangleIntersect(ray, v0, v1, v2, out Vector3 p, out var t))
                {
                    if (t < closest)
                    {
                        closest = t;
                        hitPoint = p;
                        hasHit = true;
                    }
                }
            }
        }
        return hasHit;
    }

    private int[] GetSubMeshTriangles(Mesh mesh, int subMeshIndex)
    {
        var tmp = new List<int>();
        mesh.GetTriangles(tmp, subMeshIndex);
        return tmp.ToArray();
    }

    private bool RayTriangleIntersect(Ray ray, Vector3 v0, Vector3 v1, Vector3 v2, out Vector3 hitPoint, out float distance)
    {
        hitPoint = Vector3.zero;
        distance = 0f;

        const float EPS = 1e-6f;
        var e1 = v1 - v0;
        var e2 = v2 - v0;
        var h = Vector3.Cross(ray.direction, e2);
        var a = Vector3.Dot(e1, h);
        if (a > -EPS && a < EPS)
        {
            return false;
        }

        var f = 1f / a;
        var s = ray.origin - v0;
        var u = f * Vector3.Dot(s, h);
        if (u < 0f || u > 1f)
        {
            return false;
        }
        var q = Vector3.Cross(s, e1);
        var v = f * Vector3.Dot(ray.direction, q);
        if (v < 0f || u + v > 1f)
        {
            return false;
        }
        var t = f * Vector3.Dot(e2, q);
        if (t > EPS)
        {
            distance = t;
            hitPoint = ray.origin + ray.direction * t;
            return true;
        }
        return false;
    }

    private Vector3 FindNearestVertexWorld(MeshFilter mf, Vector3 worldPoint)
    {
        var mesh = mf.sharedMesh;
        var verts = mesh.vertices;
        var l2w = mf.transform.localToWorldMatrix;
        var best = float.MaxValue;
        var bestV = worldPoint;

        for (int i = 0; i < verts.Length; i++)
        {
            Vector3 wv = l2w.MultiplyPoint3x4(verts[i]);
            float d = (wv - worldPoint).sqrMagnitude;
            if (d < best)
            {
                best = d;
                bestV = wv;
            }
        }
        return bestV;
    }

    //===Circle center math===
    private Vector3 ComputeCircleCenter(Vector3 A, Vector3 B, Vector3 C)
    {
        var normal = Vector3.Cross(B - A, C - A).normalized;

        var midAB = (A + B) * 0.5f;
        var dirAB = Vector3.Cross(B - A, normal).normalized;

        var midAC = (A + C) * 0.5f;
        var dirAC = Vector3.Cross(C - A, normal).normalized;

        return ClosestPointBetweenLines(midAB, dirAB, midAC, dirAC);
    }

    private Vector3 ClosestPointBetweenLines(Vector3 p1, Vector3 d1, Vector3 p2, Vector3 d2)
    {
        var r = p1 - p2;
        var a = Vector3.Dot(d1, d1);
        var b = Vector3.Dot(d1, d2);
        var e = Vector3.Dot(d2, d2);
        var denom = a * e - b * b;
        if (Mathf.Abs(denom) < 1e-6f)
        {
            return p1;
        }
        var c = Vector3.Dot(d1, r);
        var f = Vector3.Dot(d2, r);
        var t = (b * f - c * e) / denom;
        return p1 + d1 * t;
    }

    //===Helpful Tools===
    private bool IntersectAABB(Ray r, Bounds b)
    {
        var tmin = (b.min.x - r.origin.x) / r.direction.x;
        var tmax = (b.max.x - r.origin.x) / r.direction.x;
        if (tmin > tmax)
        {
            (tmin, tmax) = (tmax, tmin);
        }
        var tymin = (b.min.y - r.origin.y) / r.direction.y;
        var tymax = (b.max.y - r.origin.y) / r.direction.y;
        if (tymin > tymax)
        {
            (tymin, tymax) = (tymax, tymin);
        }
        if ((tmin > tymax) || (tymin > tmax))
        {
            return false;
        }
        if (tymin > tmin)
        {
            tmin = tymin;
        }
        if (tymax < tmax)
        {
            tmax = tymax;
        }
        var tzmin = (b.min.z - r.origin.z) / r.direction.z;
        var tzmax = (b.max.z - r.origin.z) / r.direction.z;
        if (tzmin > tzmax)
        {
            (tzmin, tzmax) = (tzmax, tzmin);
        }
        if ((tmin > tzmax) || (tzmin > tmax))
        {
            return false;
        }
        return true;
    }

    private static string GetHierarchyPath(GameObject go)
    {
        if (go == null) return null;
        string path = go.name;
        Transform t = go.transform;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }

    //===Clipboard===
    private void CopyAllToClipboard()
    {
        var haveRef = TryGetFirstActive(out var refIdx);
        var refPos = haveRef ? points[refIdx].position : Vector3.zero;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("== Distance Measure Tool ==");
        sb.AppendLine($"Enabled: {isEnabled}");
        sb.AppendLine($"Points: {numberOfPoints}, ModeChoice: {chosenMeasureMode}, GlobalMode: {globalMeasureMode}, Display: {displayMode}");
        sb.AppendLine("");

        sb.AppendLine("Points:");
        for (int i = 0; i < numberOfPoints; i++)
        {
            var s = points[i];
            if (!s.active)
            {
                sb.AppendLine($"  #{i + 1}: (inactive)");
                continue;
            }

            var delta = s.position - refPos;
            string goName = s.selectedGameObject != null ? s.selectedGameObject.name : "(none)";
            string path = string.IsNullOrEmpty(s.selectedFilePath) ? "(none)" : s.selectedFilePath;
            MeasureMode mode = (chosenMeasureMode == PointMeasureMode.AllPoints) ? globalMeasureMode : listMeasureMode[i];

            sb.AppendLine($"  #{i + 1} [{mode}]");
            sb.AppendLine($"     Object: {goName}");
            sb.AppendLine($"     Path:   {path}");
            sb.AppendLine($"     Pos:    ({s.position.x:F6}, {s.position.y:F6}, {s.position.z:F6})");
            sb.AppendLine($"     Δref:   ({delta.x:F6}, {delta.y:F6}, {delta.z:F6})");
        }

        sb.AppendLine("");
        sb.AppendLine("Pairwise Distances:");
        for (int i = 0; i < numberOfPoints; i++)
        {
            if (!points[i].active) continue;
            for (int j = i + 1; j < numberOfPoints; j++)
            {
                if (!points[j].active) continue;
                float d = Vector3.Distance(points[i].position, points[j].position);
                sb.AppendLine($"  d#{i + 1}-{j + 1}: {d:F6}");
            }
        }

        EditorGUIUtility.systemCopyBuffer = sb.ToString();
        ShowNotification(new GUIContent("Copied to clipboard."));
    }

    //===Settings===
    private void SaveSettings1()
    {
        var s = new SaveSettings
        {
            numberOfPoints = numberOfPoints,
            chosenMeasureMode = (int)chosenMeasureMode,
            globalMode = (int)globalMeasureMode,
            displayMode = (int)displayMode,

            isEnabled = isEnabled,

            lineColor = lineColor,
            lineSize = lineSize,
            sphereColor = sphereColor,
            sphereSize = sphereSize,
            textColorX = textColorX,
            textColorY = textColorY,
            textColorZ = textColorZ,
            textSize = textSize,

            selectionKey = selectionKey,
            enableKey = enableKey,
            clearLastKey = clearKey,
            iterateModeKey = iterateKey,
        };

        string json = JsonUtility.ToJson(s);
        EditorPrefs.SetString(PREFS_KEY, json);
    }

    private void LoadSettings()
    {
        if (!EditorPrefs.HasKey(PREFS_KEY))
        {
            return;
        }
        string json = EditorPrefs.GetString(PREFS_KEY, "");
        if (string.IsNullOrEmpty(json))
        {
            return;
        }
        try
        {
            var s = JsonUtility.FromJson<SaveSettings>(json);
            numberOfPoints = Mathf.Clamp(s.numberOfPoints, 2, 3);
            chosenMeasureMode = (PointMeasureMode)s.chosenMeasureMode;
            globalMeasureMode = (MeasureMode)s.globalMode;
            displayMode = (DisplayMode)s.displayMode;

            isEnabled = s.isEnabled;

            lineColor = s.lineColor;
            lineSize = s.lineSize;
            sphereColor = s.sphereColor;
            sphereSize = s.sphereSize;
            textColorX = s.textColorX;
            textColorY = s.textColorY;
            textColorZ = s.textColorZ;
            textSize = s.textSize;

            selectionKey = s.selectionKey;
            enableKey = s.enableKey;
            clearKey = s.clearLastKey;
            iterateKey = s.iterateModeKey;
        }
        catch
        {

        }
    }
}
