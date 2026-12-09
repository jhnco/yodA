using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneTransition : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private SpriteRenderer square;   // The 2D square object to cover

    [Header("Trigger")]
    [SerializeField] private bool shouldPan;

    [Header("Settings")]
    [SerializeField] private float panSpeed = 3f;     // Higher = snappier
    [SerializeField] private float padding = 1.1f;    // 1 = exact fit, 1.1 = 10% margin

    [Header("Scene Loading")]
    [SerializeField] private int sceneToLoad;      // Must be added in File > Build Settings
    [SerializeField] private float loadDelay = 0.25f; // Pause after the pan finishes
    [SerializeField] private float positionTolerance = 0.05f;
    [SerializeField] private float sizeTolerance = 0.05f;

    PressureFloorManager PressureFloorManager;
    private bool isLoading;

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
        if (isLoading) return;
        if (!PressureFloorManager.beatenLevel || targetCamera == null || square == null) return;

        Transform camT = targetCamera.transform;

        // Leave the parent when panning starts (keeps current world position)
        if (camT.parent != null)
            camT.SetParent(null, true);

        Bounds b = square.bounds;
        float t = 1f - Mathf.Exp(-panSpeed * Time.deltaTime);
        bool finished;

        if (targetCamera.orthographic)
        {
            Vector3 targetPos = new Vector3(b.center.x, b.center.y, camT.position.z);
            camT.position = Vector3.Lerp(camT.position, targetPos, t);

            float targetSize = Mathf.Max(b.extents.y, b.extents.x / targetCamera.aspect) * padding;
            targetCamera.orthographicSize = Mathf.Lerp(targetCamera.orthographicSize, targetSize, t);

            finished = Vector3.Distance(camT.position, targetPos) < positionTolerance &&
                       Mathf.Abs(targetCamera.orthographicSize - targetSize) < sizeTolerance;
        }
        else
        {
            float vHalfFov = targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float hHalfFov = Mathf.Atan(Mathf.Tan(vHalfFov) * targetCamera.aspect);
            float distance = Mathf.Max(b.extents.y / Mathf.Tan(vHalfFov),
                                       b.extents.x / Mathf.Tan(hHalfFov)) * padding;

            Vector3 targetPos = new Vector3(b.center.x, b.center.y, b.center.z - distance);
            camT.position = Vector3.Lerp(camT.position, targetPos, t);

            finished = Vector3.Distance(camT.position, targetPos) < positionTolerance;
        }

        if (finished)
        {
            isLoading = true;
            Invoke(nameof(LoadNextScene), loadDelay);
        }
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}