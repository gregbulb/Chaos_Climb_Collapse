using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenScaleTransform))]
public class XTweenScaleTransformEditor : XTweenEditorBase 
{
    public override void OnInspectorGUI() {
        serializedObject.Update();
        DrawTweener();
        DrawEventData();
        serializedObject.ApplyModifiedProperties();
    }
}
