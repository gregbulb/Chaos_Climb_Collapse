using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenBlink))]
public class XTweenBlinkEditor : XTweenEditorBase {

	public SerializedProperty deactivateWhenDone;
	public SerializedProperty count;

	public override void OnEnable() {
		from = serializedObject.FindProperty("from");
		to = serializedObject.FindProperty("to");
		includeChildren = serializedObject.FindProperty("includeChildren");
		deactivateWhenDone = serializedObject.FindProperty("deactivateWhenDone");
		count = serializedObject.FindProperty("count");
		startDelay = serializedObject.FindProperty("startDelay");
		duration = serializedObject.FindProperty("duration");
		ignoreTimescale = serializedObject.FindProperty("ignoreTimescale");
	}
    /// <summary>
    /// Changes the inspector
    /// </summary>
    public override void OnInspectorGUI ()
	{
		serializedObject.Update();
		EditorGUILayout.PropertyField(from, new GUIContent("On Time"));
		EditorGUILayout.PropertyField(to, new GUIContent("Off Time"));
		EditorGUILayout.PropertyField(count, new GUIContent("Count"));
		EditorGUILayout.PropertyField(deactivateWhenDone, new GUIContent("Deactivate On Done"));
		EditorGUILayout.PropertyField(includeChildren, new GUIContent("Include Children"));
		
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
