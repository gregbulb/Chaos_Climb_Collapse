using UnityEngine;

//--------------------------------------------------------------------
// AutoAssignRespawnIndexes automatically assigns the index of each
// RespawnPointSetter under child InSceneLevel objects based on hierarchy order.
//--------------------------------------------------------------------
[ExecuteAlways] // works both in Play mode and in Editor
public class AutoAssignRespawnIndexes : MonoBehaviour
{
    void Awake()
    {
        AssignIndexes();
    }

#if UNITY_EDITOR
    void Update()
    {
        // Keep updated in Editor for convenience
        if (!Application.isPlaying)
            AssignIndexes();
    }
#endif

    void AssignIndexes()
    {
        // Iterate through all direct children
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            // Find RespawnPointSetter in this child or its children
            RespawnPointSetter setter = child.GetComponentInChildren<RespawnPointSetter>(true);
            if (setter != null)
            {
                // Assign index based on hierarchy order
                var serializedObject = new UnityEditor.SerializedObject(setter);
                serializedObject.FindProperty("m_Index").intValue = i;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
