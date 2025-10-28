using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenText))]
public class XTweenTextEditor : XTweenEditorBase {

    private SerializedProperty values;

    public override void OnEnable() {
        values = serializedObject.FindProperty("values");
        playStyle = serializedObject.FindProperty("playStyle");
        animationCurve = serializedObject.FindProperty("animationCurve");
        duration = serializedObject.FindProperty("duration");
        startDelay = serializedObject.FindProperty("startDelay");
        ignoreTimescale = serializedObject.FindProperty("ignoreTimescale");
    }
    public override void OnInspectorGUI() {
        serializedObject.Update();

        EditorGUILayout.PropertyField(values, new GUIContent("Text Values"), true);
        serializedObject.ApplyModifiedProperties();

        DrawTweener();
        DrawEventData();
    }

    /// <summary>
    /// Tweener values that belong in the inspector
    /// </summary>
    public override void DrawTweener() {
        EditorGUILayout.PropertyField(playStyle, new GUIContent("Play Style"), true);
        EditorGUILayout.PropertyField(animationCurve, new GUIContent("Animation Curve"), true);
        EditorGUILayout.PropertyField(duration, new GUIContent("Duration"), true);
        if (duration.floatValue < 0.0f) duration.floatValue = 0.0f;
        EditorGUILayout.PropertyField(startDelay, new GUIContent("Start Delay"), true);
        if (startDelay.floatValue < 0.0f) startDelay.floatValue = 0.0f;
        EditorGUILayout.PropertyField(ignoreTimescale, new GUIContent("Ignore Time Scale"), true);
    }
}