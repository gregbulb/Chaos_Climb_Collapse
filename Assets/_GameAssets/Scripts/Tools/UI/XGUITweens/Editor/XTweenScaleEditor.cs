using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenScale))]
public class XTweenScaleEditor : XTweenEditorBase 
{
    public override void OnInspectorGUI() {
        serializedObject.Update();
        DrawTweener();
        DrawEventData();
        serializedObject.ApplyModifiedProperties();
    }
}
