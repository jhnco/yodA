using UnityEngine;

public class sceneTransition : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private SpriteRenderer square;   // The 2D square object to cover

    [Header("Trigger")]
    [SerializeField] private bool shouldPan;          // Set this true (inspector or from other scripts)

    [Header("Settings")]
    [SerializeField] private float panSpeed = 3f;     // Higher = snappier
    [SerializeField] private float padding = 1.1f;    // 1 = exact fit, 1.1 = 10% margin

    PressureFloorManager PressureFloorManager;
    public bool ShouldPan
    {
        get => shouldPan;
        set => shouldPan = value;
    }

    private void Awake()
    {
        PressureFloorManager = FindFirstObjectByType<PressureFloorManager>();
    }
    private void Reset()
    {
        targetCamera = Camera.main;
    }

    private void Update()
    {
        if (!PressureFloorManager.beatenLevel || targetCamera == null || square == null) return;

        Transform camT = targetCamera.transform;

        // Leave the parent when panning starts (keeps current world position)
        if (camT.parent != null)
            camT.SetParent(null, true);

        Bounds b = square.bounds;
        float t = 1f - Mathf.Exp(-panSpeed * Time.deltaTime);

        if (targetCamera.orthographic)
        {
            // Center on the square, keep the camera's current Z
            Vector3 targetPos = new Vector3(b.center.x, b.center.y, camT.position.z);
            camT.position = Vector3.Lerp(camT.position, targetPos, t);

            // Size so the square fits both vertically and horizontally
            float targetSize = Mathf.Max(b.extents.y, b.extents.x / targetCamera.aspect) * padding;
            targetCamera.orthographicSize = Mathf.Lerp(targetCamera.orthographicSize, targetSize, t);
        }
        else
        {
            // Perspective: keep Z axis view, back off until the square fits
            float vHalfFov = targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float hHalfFov = Mathf.Atan(Mathf.Tan(vHalfFov) * targetCamera.aspect);
            float distance = Mathf.Max(b.extents.y / Mathf.Tan(vHalfFov),
                                       b.extents.x / Mathf.Tan(hHalfFov)) * padding;

            Vector3 targetPos = new Vector3(b.center.x, b.center.y, b.center.z - distance);
            camT.position = Vector3.Lerp(camT.position, targetPos, t);
        }
    }
}
