using UnityEngine;
using System.Collections;
using UnityEditor;

[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenAlpha))]
public class XTweenAlphaEditor : XTweenEditorBase {

    public override void OnInspectorGUI() {
        serializedObject.Update();
        DrawTweener();
        DrawEventData();
        serializedObject.ApplyModifiedProperties();
    }
}
