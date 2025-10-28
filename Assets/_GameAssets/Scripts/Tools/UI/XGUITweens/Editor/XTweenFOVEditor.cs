using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenFOV))]
public class XTweenFOVEditor : XTweenEditorBase {
	public override void OnEnable() {
		from = serializedObject.FindProperty("from");
		to = serializedObject.FindProperty("to");
		playStyle = serializedObject.FindProperty("playStyle");
		animationCurve = serializedObject.FindProperty("animationCurve");
		duration = serializedObject.FindProperty("duration");
		startDelay = serializedObject.FindProperty("startDelay");
		ignoreTimescale = serializedObject.FindProperty("ignoreTimescale");
	}

	/// <summary>
	/// Changes the inspector
	/// </summary>
	public override void OnInspectorGUI() {
		serializedObject.Update();
		DrawTweener();
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
