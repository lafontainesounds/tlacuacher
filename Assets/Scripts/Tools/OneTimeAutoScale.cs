using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class OneTimeAutoScale : MonoBehaviour
{
    [Header("Target Size")]
    [Tooltip("Desired height in Unity units (1 unit = 1 tile, if you're using tile-based Frogger scale).")]
    public float desiredHeight = 0.7f;

    [Header("What to scale")]
    [Tooltip("If empty, it will use the first Renderer found in children.")]
    public Renderer targetRenderer;

    [Tooltip("Scale this transform. Leave empty to scale this GameObject's transform.")]
    public Transform scaleRoot;

    [Header("Optional Grounding")]
    [Tooltip("After scaling, move object so the bottom of the renderer touches this Y level.")]
    public bool snapToGround = true;

    [Tooltip("Ground Y level (usually 0).")]
    public float groundY = 0f;

    [Tooltip("Extra lift if you want it slightly above ground.")]
    public float groundOffset = 0f;

    [ContextMenu("Auto Scale Now (One Time)")]
    public void AutoScaleNow()
    {
        if (scaleRoot == null) scaleRoot = transform;
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();

        if (targetRenderer == null)
        {
            Debug.LogWarning("OneTimeAutoScale: No Renderer found in this object or children.");
            return;
        }

        // Current height in world units
        float currentHeight = targetRenderer.bounds.size.y;

        if (currentHeight <= 0.0001f)
        {
            Debug.LogWarning("OneTimeAutoScale: Renderer height too small (is the mesh imported correctly?).");
            return;
        }

        float scaleFactor = desiredHeight / currentHeight;

        // Apply scale uniformly
        scaleRoot.localScale = scaleRoot.localScale * scaleFactor;

        // Recalculate bounds after scaling (Unity updates bounds next frame sometimes,
        // so we force an approximate recalculation by reading again immediately).
        Bounds b = targetRenderer.bounds;

        if (snapToGround)
        {
            float bottomY = b.min.y;
            float deltaY = (groundY + groundOffset) - bottomY;
            scaleRoot.position = new Vector3(scaleRoot.position.x, scaleRoot.position.y + deltaY, scaleRoot.position.z);
        }

        Debug.Log($"OneTimeAutoScale: Scaled '{scaleRoot.name}' by {scaleFactor:F3} to height ~{desiredHeight}.");
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(OneTimeAutoScale))]
    public class OneTimeAutoScaleEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            OneTimeAutoScale tool = (OneTimeAutoScale)target;

            GUILayout.Space(10);
            if (GUILayout.Button("Auto Scale Now (One Time)"))
            {
                Undo.RecordObject(tool.transform, "Auto Scale Enemy");
                tool.AutoScaleNow();
                EditorUtility.SetDirty(tool);
            }

            GUILayout.Space(4);
            EditorGUILayout.HelpBox(
                "Use once: click the button, then remove this component (or disable it).",
                MessageType.Info
            );
        }
    }
#endif
}