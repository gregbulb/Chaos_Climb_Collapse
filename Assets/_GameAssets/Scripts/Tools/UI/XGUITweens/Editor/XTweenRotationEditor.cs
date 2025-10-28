using UnityEngine;
using System.Collections;
using UnityEditor;
[CanEditMultipleObjects]
[CustomEditor(typeof(XTweenRotation))]
public class XTweenRotationEditor : XTweenEditorBase {

	public override void OnInspectorGUI() {
		serializedObject.Update();
		DrawTweener();
		DrawEventData();
		serializedObject.ApplyModifiedProperties();
	}

}
