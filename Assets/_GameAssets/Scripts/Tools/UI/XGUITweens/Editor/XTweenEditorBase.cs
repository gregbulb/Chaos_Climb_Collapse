using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class XTweenEditorBase : Editor {
    public SerializedProperty from;
    public SerializedProperty to;
    public SerializedProperty includeChildren;
    public SerializedProperty playStyle;
    public SerializedProperty animationCurve;
    public SerializedProperty duration;
    public SerializedProperty startDelay;
    public SerializedProperty ignoreTimescale;

    public virtual void OnEnable() {
        from = serializedObject.FindProperty("from");
        to = serializedObject.FindProperty("to");
        includeChildren = serializedObject.FindProperty("includeChildren");
        playStyle = serializedObject.FindProperty("playStyle");
        animationCurve = serializedObject.FindProperty("animationCurve");
        duration = serializedObject.FindProperty("duration");
        startDelay = serializedObject.FindProperty("startDelay");
        ignoreTimescale = serializedObject.FindProperty("ignoreTimescale");
    }
    /// <summary>
    /// Tweener values that belong in the inspector
    /// </summary>
    public virtual void DrawTweener() {
        if (from != null)
            EditorGUILayout.PropertyField(from, new GUIContent("From"), true);
        if (to != null)
            EditorGUILayout.PropertyField(to, new GUIContent("To"), true);
        if (includeChildren != null) {
            EditorGUILayout.PropertyField(includeChildren, new GUIContent("Include Children"), true);
        }
        EditorGUILayout.PropertyField(playStyle, new GUIContent("Play Style"), true);
        EditorGUILayout.PropertyField(animationCurve, new GUIContent("Animation Curve"), true);
        EditorGUILayout.PropertyField(duration, new GUIContent("Duration"), true);
        if (duration.floatValue < 0.0f) duration.floatValue = 0.0f;
        EditorGUILayout.PropertyField(startDelay, new GUIContent("Start Delay"), true);
        if (startDelay.floatValue < 0.0f) startDelay.floatValue = 0.0f;
        EditorGUILayout.PropertyField(ignoreTimescale, new GUIContent("Ignore Time Scale"), true);
    }

    public void DrawEventData() {
        SerializedProperty eventsArray = this.serializedObject.FindProperty("events");

        for (int i = 0; i < eventsArray.arraySize; i++) {
            SerializedProperty eventItem = eventsArray.GetArrayElementAtIndex(i);
            EditorGUILayout.PropertyField(eventItem.FindPropertyRelative("EventToPlay"), true);
            EditorGUILayout.Slider(eventItem.FindPropertyRelative("timeToInvoke"), 0.0f, duration.floatValue, "Time To Invoke");
            if ((XTweener.Style)this.serializedObject.FindProperty("playStyle").intValue == XTweener.Style.PingPong) {
                EditorGUILayout.PropertyField(eventItem.FindPropertyRelative("direction"), true);
            }
        }

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Add Event")) {
            eventsArray.arraySize++;
        }
        if (eventsArray.arraySize > 0) {
            if (GUILayout.Button("Remove Event")) {
                eventsArray.arraySize--;
            }
        }
        GUILayout.EndHorizontal();
    }
}
