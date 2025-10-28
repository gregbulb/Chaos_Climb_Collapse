using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenColor))]
public class XTweenColorEditor : XTweenEditorBase {
	/// <summary>
	/// Changes the inspector
	/// </summary>
	public override void OnInspectorGUI ()
	{
		serializedObject.Update();
		DrawTweener();
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}
}
