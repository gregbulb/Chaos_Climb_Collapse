using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenWidth))]
public class XTweenWidthEditor : XTweenEditorBase 
{
    public override void OnInspectorGUI() {
        serializedObject.Update();
        DrawTweener();
        DrawEventData();
        serializedObject.ApplyModifiedProperties();
    }
}