using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(ComplexMeshCreator))]
public class ComplexMeshCreatorEditor : Editor
{
    private ComplexMeshCreator _base;

    private SerializedProperty _script;
    private SerializedProperty _quality;

    private SerializedProperty _parameters;
    private SerializedProperty _paramConcavity;
    private SerializedProperty _paramAlpha;

    private SerializedProperty _colliderData;
    private SerializedProperty _colliders;
    private SerializedProperty _isTrigger;
    private SerializedProperty _physicsMaterial;
    private SerializedProperty _hideColliders;
    private SerializedProperty _combineBeforeCompute;

    private string[] _qualityNames = { "Low", "Medium", "High", "Insane", "Custom" };

    public override void OnInspectorGUI()
    {
        Properties();

        ScriptField();

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        ValidateColliders();

        QualityButtons();

        CalculateColliderButtons();
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        DataSettings();
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        ColliderSettings();
        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }

    private void Properties()
    {
        _base = (ComplexMeshCreator)target;

        _quality = serializedObject.FindProperty("_qualityLevel");
        _colliderData = serializedObject.FindProperty("_data");
        _colliders = serializedObject.FindProperty("_colliders");
        
    }

    private void ScriptField()
    {
        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.PropertyField(_script);
        EditorGUI.EndDisabledGroup();
    }

    private void QualityButtons()
    {

    }

    private bool IsQualityEqual()
    {
        return true;
    }

    private bool IsConvexEqual()
    {
        return true;
    }

    private int Resolution(int quality)
    {
        return quality;
    }

    private int ConvexHulls(int quality)
    {
        return quality;
    }

    private void ApplyDefaultParams(int quality)
    {

    }

    private void CalculateColliderButtons()
    {

    }

    private void CalculateColliders(Params _parameters, ComplexMeshCreatorData _data, bool combine)
    {

    }

    private Mesh CombineMeshes(List<Mesh> meshes, List<Matrix4x4> transform)
    {
        return meshes[0];
    }

    private Mesh ExtractSubmesh(Mesh mesh, int submesh)
    {
        return mesh;
    }

    private T[] RangeSubset<T>(T[] array, int startIndex, int length)
    {
        return array;
    }

    private void ValidateColliders()
    {

    }

    private void DataSettings()
    {

    }

    private void ColliderSettings()
    {

    }

    private void ShowMissingMeshFilter()
    {

    }

    private void ShowMissingMeshes()
    {

    }
}
