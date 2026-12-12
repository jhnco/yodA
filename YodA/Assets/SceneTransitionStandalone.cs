using UnityEngine;
using UnityEngine.SceneManagement;

// Standalone version: no dependency on PressureFloorManager.
// Start the transition by ticking "Should Pan" in the Inspector,
// setting ShouldPan = true from code, or calling StartTransition().
public class SceneTransitionStandalone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private SpriteRenderer square;

    [Header("Trigger")]
    [Tooltip("When this becomes true, the camera pans to the square and then loads the scene.")]
    [SerializeField] private bool shouldPan;

    [Header("Settings")]
    [SerializeField] private float panSpeed = 3f;
    [SerializeField] private float padding = 1.1f;

    [Header("Scene Loading")]
    [Tooltip("Build index of the scene to load (must be in File > Build Profiles / Build Settings).")]
    [SerializeField] private int sceneToLoad;
    [SerializeField] private float loadDelay = 0.25f;
    [SerializeField] private float positionTolerance = 0.05f;
    [SerializeField] private float sizeTolerance = 0.05f;

    private bool isLoading;

    public bool ShouldPan
    {
        get => shouldPan;
        set => shouldPan = value;
    }

    /// <summary>Starts the pan + scene load. Can be called from other scripts or UnityEvents.</summary>
    public void StartTransition()
    {
        shouldPan = true;
    }

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void Reset()
    {
        targetCamera = Camera.main;
    }

    private void Update()
    {
        if (isLoading) return;

        if (!shouldPan || targetCamera == null || square == null)
            return;

        Transform camT = targetCamera.transform;

        // Leave the parent when panning starts.
        if (camT.parent != null)
            camT.SetParent(null, true);

        // Smoothly rotate the camera's Y rotation to 0 degrees.
        float t = 1f - Mathf.Exp(-panSpeed * Time.deltaTime);

        Vector3 currentRotation = camT.eulerAngles;
        Quaternion targetRotation = Quaternion.Euler(
            currentRotation.x,
            0f,
            currentRotation.z
        );

        camT.rotation = Quaternion.Slerp(
            camT.rotation,
            targetRotation,
            t
        );

        Bounds b = square.bounds;
        bool finished;

        if (targetCamera.orthographic)
        {
            Vector3 targetPos = new Vector3(
                b.center.x,
                b.center.y,
                camT.position.z
            );

            camT.position = Vector3.Lerp(camT.position, targetPos, t);

            float targetSize = Mathf.Max(
                b.extents.y,
                b.extents.x / targetCamera.aspect
            ) * padding;

            targetCamera.orthographicSize = Mathf.Lerp(
                targetCamera.orthographicSize,
                targetSize,
                t
            );

            finished =
                Vector3.Distance(camT.position, targetPos) < positionTolerance &&
                Mathf.Abs(targetCamera.orthographicSize - targetSize) < sizeTolerance &&
                Mathf.Abs(Mathf.DeltaAngle(camT.eulerAngles.y, 0f)) < 0.1f;
        }
        else
        {
            float vHalfFov = targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;

            float hHalfFov = Mathf.Atan(
                Mathf.Tan(vHalfFov) * targetCamera.aspect
            );

            float distance = Mathf.Max(
                b.extents.y / Mathf.Tan(vHalfFov),
                b.extents.x / Mathf.Tan(hHalfFov)
            ) * padding;

            Vector3 targetPos = new Vector3(
                b.center.x,
                b.center.y,
                b.center.z - distance
            );

            camT.position = Vector3.Lerp(camT.position, targetPos, t);

            finished =
                Vector3.Distance(camT.position, targetPos) < positionTolerance &&
                Mathf.Abs(Mathf.DeltaAngle(camT.eulerAngles.y, 0f)) < 0.1f;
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