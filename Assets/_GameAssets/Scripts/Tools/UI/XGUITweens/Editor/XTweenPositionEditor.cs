using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenPosition))]
public class XTweenPositionEditor : XTweenEditorBase {

	private SerializedProperty relativeToObject;

    public override void OnEnable() {
		base.OnEnable();
		relativeToObject = this.serializedObject.FindProperty("relativeToObject");

	}

    public override void OnInspectorGUI ()
	{
		serializedObject.Update();
		DrawTweener();
		EditorGUILayout.PropertyField(relativeToObject, new GUIContent("Relative To Object"), true);
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
