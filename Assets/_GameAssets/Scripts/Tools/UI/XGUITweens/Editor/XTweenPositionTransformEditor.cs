using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenPositionTransform))]
public class XTweenPositionTransformEditor : XTweenEditorBase {

	private SerializedProperty relativeToObject;
	private SerializedProperty isLocal;
	private SerializedProperty x;
	private SerializedProperty y;
	private SerializedProperty z;

	public override void OnEnable() {
		base.OnEnable();
		relativeToObject = this.serializedObject.FindProperty("relativeToObject");
		isLocal = this.serializedObject.FindProperty("isLocal");
		x = this.serializedObject.FindProperty("checkX");
		y = this.serializedObject.FindProperty("checkY");
		z = this.serializedObject.FindProperty("checkZ");
	}

	public override void OnInspectorGUI() {
		serializedObject.Update();
		DrawTweener();
		EditorGUILayout.PropertyField(relativeToObject, new GUIContent("Relative To Object"), true);
		EditorGUILayout.PropertyField(isLocal, new GUIContent("Is Local"), true);
		EditorGUILayout.PropertyField(x, new GUIContent("Apply to X"), true);
		EditorGUILayout.PropertyField(y, new GUIContent("Apply to Y"), true);
		EditorGUILayout.PropertyField(z, new GUIContent("Apply to Z"), true);
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
