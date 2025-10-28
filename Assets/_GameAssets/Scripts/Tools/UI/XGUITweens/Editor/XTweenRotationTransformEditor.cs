using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenRotationTransform))]
public class XTweenRotationTransformEditor : XTweenEditorBase {
	private SerializedProperty isLocal;

	public override void OnEnable() {
		base.OnEnable();
		isLocal = this.serializedObject.FindProperty("isLocal");
	}

	public override void OnInspectorGUI() {
		serializedObject.Update();
		DrawTweener();
		EditorGUILayout.PropertyField(isLocal, new GUIContent("Is Local"), true);
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
