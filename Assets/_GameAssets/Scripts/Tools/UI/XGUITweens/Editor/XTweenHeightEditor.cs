using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenHeight))]
public class XTweenHeightEditor : XTweenEditorBase {
    /// <summary>
    /// Changes the inspector
    /// </summary>
    public override void OnInspectorGUI() {
        serializedObject.Update();
        DrawTweener();
        DrawEventData();
        serializedObject.ApplyModifiedProperties();
    }

}