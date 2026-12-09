using System.Collections.Generic;
using UnityEngine;

public class SmileyFlowerAnimator : MonoBehaviour
{
    [Tooltip("Flowers with the same Id share their animation state across scenes. Leave empty to use the object's name.")]
    public string flowerId = "";

    [Header("Sway (side to side)")]
    public float swayDegrees = 6f;
    public float swaySpeed = 1.5f;

    [Header("Nod (front to back)")]
    public float nodDegrees = 3f;
    public float nodSpeed = 1.1f;

    [Header("Bob (up and down)")]
    public float bobHeight = 0.02f;
    public float bobSpeed = 2.2f;

    [Header("Click wiggle")]
    public float wiggleDegrees = 25f;
    public float wiggleDuration = 0.6f;

    class State
    {
        public float time;          // this flower's own animation clock
        public float wiggleElapsed = -1f; // -1 = not wiggling
    }

    // Survives scene loads (static). Cleared when you press Play so editor sessions start fresh.
    static readonly Dictionary<string, State> saved = new Dictionary<string, State>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { saved.Clear(); }

    Vector3 startPos;
    State state;

    string Key { get { return string.IsNullOrEmpty(flowerId) ? gameObject.name : flowerId; } }

    void Start()
    {
        startPos = transform.localPosition;

        if (!saved.TryGetValue(Key, out state))
        {
            state = new State { time = Random.value * 10f }; // random start so flowers don't move in sync
            saved[Key] = state;
        }
        // If it was saved by an earlier scene, we just keep using that same State object,
        // so the pose below is exactly where the last scene stopped.
        Apply();
    }

    void Update()
    {
        state.time += Time.deltaTime;
        if (state.wiggleElapsed >= 0f)
        {
            state.wiggleElapsed += Time.deltaTime;
            if (state.wiggleElapsed >= wiggleDuration) state.wiggleElapsed = -1f;
        }
        Apply();
    }

    void Apply()
    {
        float t = state.time;
        float sway = Mathf.Sin(t * swaySpeed) * swayDegrees;
        float nod = Mathf.Sin(t * nodSpeed) * nodDegrees;

        float wiggle = 0f;
        if (state.wiggleElapsed >= 0f)
        {
            float k = state.wiggleElapsed / wiggleDuration;
            wiggle = Mathf.Sin(k * Mathf.PI * 6f) * (1f - k) * wiggleDegrees;
        }

        transform.localRotation = Quaternion.Euler(nod, 0f, sway + wiggle);
        transform.localPosition = startPos + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobHeight);
    }

    // Needs a Collider on the flower (Add Component > Capsule Collider).
    void OnMouseDown() { state.wiggleElapsed = 0f; }
}
