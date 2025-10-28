using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenRectPosition))]
public class XTweenRectPositionEditor : XTweenEditorBase {

    private SerializedProperty minFrom;
    private SerializedProperty maxFrom;
    private SerializedProperty minTo;
    private SerializedProperty maxTo;



    public override void OnEnable() {
        minFrom = serializedObject.FindProperty("minFrom");
        maxFrom = serializedObject.FindProperty("maxFrom");
        minTo = serializedObject.FindProperty("minTo");
        maxTo = serializedObject.FindProperty("maxTo");

        includeChildren = serializedObject.FindProperty("includeChildren");
        playStyle = serializedObject.FindProperty("playStyle");
        animationCurve = serializedObject.FindProperty("animationCurve");
        duration = serializedObject.FindProperty("duration");
        startDelay = serializedObject.FindProperty("startDelay");
        ignoreTimescale = serializedObject.FindProperty("ignoreTimescale");
    }
    public override void OnInspectorGUI() {
        serializedObject.Update();

        EditorGUILayout.PropertyField(minFrom, new GUIContent("Min From"), true);
        EditorGUILayout.PropertyField(maxFrom, new GUIContent("Max From"), true);
        EditorGUILayout.PropertyField(minTo, new GUIContent("Min To"), true);
        EditorGUILayout.PropertyField(maxTo, new GUIContent("Max To"), true);

        DrawUILine(Color.gray);
        if (!this.serializedObject.isEditingMultipleObjects) {
            if (GUILayout.Button("Set From Values from Transform")) {
                foreach (var obj in this.serializedObject.targetObjects) {
                    XTweenRectPosition myTarget = (XTweenRectPosition)obj;
                    minFrom.vector2Value = myTarget.GetComponent<RectTransform>().anchorMin;
                    maxFrom.vector2Value = myTarget.GetComponent<RectTransform>().anchorMax;
                    EditorUtility.SetDirty(myTarget);
                }
            }
            if (GUILayout.Button("Set To Values From Transform")) {
                foreach (var obj in this.serializedObject.targetObjects) {
                    XTweenRectPosition myTarget = obj as XTweenRectPosition;
                    minTo.vector2Value = myTarget.GetComponent<RectTransform>().anchorMin;
                    maxTo.vector2Value = myTarget.GetComponent<RectTransform>().anchorMax;
                    EditorUtility.SetDirty(myTarget);
                }
            }
            DrawUILine(Color.gray);
            if (GUILayout.Button("Set Anchors to FROM Values")) {
                foreach (var obj in this.serializedObject.targetObjects) {
                    XTweenRectPosition myTarget = obj as XTweenRectPosition;
                    myTarget.GetComponent<RectTransform>().anchorMin = minFrom.vector2Value;
                    myTarget.GetComponent<RectTransform>().anchorMax = maxFrom.vector2Value;
                    EditorUtility.SetDirty(myTarget);
                }
            }
            if (GUILayout.Button("Set Anchors to TO Values")) {
                foreach (var obj in this.serializedObject.targetObjects) {
                    XTweenRectPosition myTarget = obj as XTweenRectPosition;
                    myTarget.GetComponent<RectTransform>().anchorMin = minTo.vector2Value;
                    myTarget.GetComponent<RectTransform>().anchorMax = maxTo.vector2Value;
                    EditorUtility.SetDirty(myTarget);
                }
            }
        } else {
            GUILayout.Label("BUTTONS DISABLED: Too dangerous with multiple selections!");
        }
        DrawUILine(Color.gray);
        DrawTweener();
        serializedObject.ApplyModifiedProperties();
    }

    public void DrawUILine(Color color, int thickness = 2, int padding = 10) {
        Rect r = EditorGUILayout.GetControlRect(GUILayout.Height(padding + thickness));
        r.height = thickness;
        r.y += padding / 2;
        r.x -= 2;
        r.width += 6;
        EditorGUI.DrawRect(r, color);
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
