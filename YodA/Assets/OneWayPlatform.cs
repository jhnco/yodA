using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class OneWayPlatform : MonoBehaviour
{
    [Tooltip("Must match the layer ticked in PlayerMovement's Floor field")]
    [SerializeField] private string floorLayerName = "Floor";

    [Tooltip("How far the feet can dip into the top and still land")]
    [SerializeField] private float landingTolerance = 0.1f;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private Collider2D playerCollider;
    private Rigidbody2D playerBody;
    private float targetY;
    private float speed;
    private bool moving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        box = GetComponent<BoxCollider2D>();
        box.isTrigger = false;
        box.enabled = true;
        rb.simulated = true;
        box.usedByEffector = false; // one-way is handled below
        FitColliderToSprite();

        int floorLayer = LayerMask.NameToLayer(floorLayerName);
        if (floorLayer < 0) Debug.LogError("No layer named " + floorLayerName, this);
        else gameObject.layer = floorLayer;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null)
        {
            Debug.LogError("No PlayerMovement found in the scene", this);
            return;
        }

        playerCollider = player.GetComponent<Collider2D>();
        playerBody = player.GetComponent<Rigidbody2D>();
        playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void FitColliderToSprite()
    {
        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite == null) return;

        box.compositeOperation = Collider2D.CompositeOperation.None;
        box.edgeRadius = 0f;

        Vector3 scale = transform.lossyScale;
        box.size = new Vector2(
            sprite.bounds.size.x / Mathf.Abs(scale.x),
            sprite.bounds.size.y / Mathf.Abs(scale.y));
        box.offset = transform.InverseTransformPoint(sprite.bounds.center);
    }

    // Called by the spawner
    public void ShootTo(float y, float moveSpeed)
    {
        targetY = y;
        speed = moveSpeed;
        moving = true;
    }

    private void FixedUpdate()
    {
        UpdateCollision();

        if (!moving) return;

        float newY = Mathf.MoveTowards(rb.position.y, targetY, speed * Time.fixedDeltaTime);
        rb.MovePosition(new Vector2(rb.position.x, newY));

        if (newY == targetY)
            moving = false;
    }

    private void UpdateCollision()
    {
        if (playerCollider == null) return;

        // Allow for how far the two can close in on each other in one physics step
        float closing = Mathf.Max(0f, -playerBody.linearVelocity.y) + (moving ? speed : 0f);
        float allowance = landingTolerance + closing * Time.fixedDeltaTime;

        bool above = playerCollider.bounds.min.y >= box.bounds.max.y - allowance;
        Physics2D.IgnoreCollision(playerCollider, box, !above);
    }
}