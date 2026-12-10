using System;
using UnityEngine;

public class LeafPickup : MonoBehaviour
{
    [Header("Idle Bob")]
    public float bobHeight = 0.15f;
    public float bobSpeed = 2f;

    [Header("Pickup Arc")]
    public float arcDuration = 0.6f;
    public float endScale = 0.1f;          // how tiny it gets at the end
    public Vector2 backOffset = new Vector2(-0.2f, 0f); // used if the player has no "BackPoint" child
    public bool destroyOnFinish = true;

    Vector3 startPos;
    Vector3 startScale;
    public bool collected;
    float t;
    Transform target;
    Vector3 arcStart;
    float arcSign;
    SpriteRenderer sr, playerSr;

    void Start()
    {
        startPos = transform.position;
        startScale = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!collected)
        {
            // idle bob on Y
            float y = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = startPos + new Vector3(0f, y, 0f);
            return;
        }

        t += Time.deltaTime / arcDuration;
        float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

        // the back position is recalculated every frame so it follows a moving player
        Vector3 end = target.position + (Vector3)backOffset;
        Vector3 center = (arcStart + end) * 0.5f;
        Vector3 offset = arcStart - center;

        // rotate the offset up to 180 degrees around the center = half circle
        float angle = e * Mathf.PI * arcSign;
        float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
        Vector3 rotated = new Vector3(offset.x * cos - offset.y * sin,
                                      offset.x * sin + offset.y * cos, 0f);

        transform.position = center + rotated;
        transform.localScale = Vector3.Lerp(startScale, startScale * endScale, e);

        // past the halfway point, slip behind the player so it looks like it enters the back
        if (sr && playerSr && e > 0.5f)
        {
            sr.sortingLayerID = playerSr.sortingLayerID;
            sr.sortingOrder = playerSr.sortingOrder - 1;
        }

        if (t >= 1f)
        {
            if (destroyOnFinish) Destroy(gameObject);
            else gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        target = other.transform;

        // optional: put an empty child called "BackPoint" on the player to choose the exact spot
        Transform back = target.Find("BackPoint");
        if (back) { target = back; backOffset = Vector2.zero; }

        playerSr = other.GetComponentInChildren<SpriteRenderer>();
        arcStart = transform.position;

        // choose the rotation direction so the arc swings over the top
        arcSign = (arcStart.x >= target.position.x) ? 1f : -1f;

        GetComponent<Collider2D>().enabled = false;
    }
}