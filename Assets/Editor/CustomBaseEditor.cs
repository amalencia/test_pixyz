using UnityEngine;
using UnityEditor;

/// <summary>
/// Base Custom Editor class with handy methods.  Intended to be used for any custom editor
/// </summary>
public class CustomBaseEditor : Editor
{
    /// <summary>
    /// Draw the default, non-editable script field.  Useful when creating a custom Inspector but want to look like a default.  
    /// Plus, click on the field to pink the Script in the Project Window
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public void DrawNonEditableScriptReference<T>() where T : Object
    {
        GUI.enabled = false;

        if(typeof(ScriptableObject).IsAssignableFrom(typeof(T)))
        {
            EditorGUILayout.ObjectField("Script", MonoScript.FromScriptableObject((ScriptableObject)target), typeof(T), false);
        } else if (typeof(MonoBehaviour).IsAssignableFrom(typeof(T)))
        {
            EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour((MonoBehaviour)target), typeof(T), false);
        }

        GUI.enabled = true;
    }
}
