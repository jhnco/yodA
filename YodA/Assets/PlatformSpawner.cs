using System.Collections;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField] private OneWayPlatform platformPrefab;

    [Header("Colors (one is picked at random)")]
    [SerializeField]
    private Color[] leafColors =
    {
        new Color(1f, 0.1f, 0.5f),    // pink
        new Color(1f, 0.9f, 0f),      // yellow
        new Color(1f, 0.1f, 0.1f),    // red
        new Color(1f, 0.5f, 0f),      // orange
        new Color(0.2f, 0.85f, 0.25f),// green
        new Color(0f, 0.7f, 1f),      // blue
        new Color(0.6f, 0.2f, 0.9f),  // purple
        new Color(1f, 0f, 1f)         // magenta
    };

    [Header("Timing")]
    [SerializeField] private float spawnDelay = 1f;
    [SerializeField] private float shootSpeed = 15f;

    [Header("Height above previous platform")]
    [SerializeField] private float minGap = 2f;
    [SerializeField] private float maxGap = 3.5f;

    [Header("Stopping")]
    [SerializeField] private string stopTag = "Ceiling";
    [Tooltip("Safety limit in case nothing with the tag is above")]
    [SerializeField] private int maxPlatforms = 100;

    [Header("Restarting")]
    [Tooltip("How far the spawner has to move before the platforms start over")]
    [SerializeField] private float restartDistance = 1f;

    private Vector3 startPosition;
    private Coroutine spawning;

    private void Start()
    {
        Restart();
    }

    private void Update()
    {
        // Measured from where this stack started, so small jitters are ignored
        if (Vector2.Distance(transform.position, startPosition) >= restartDistance)
        {
            Restart();
        }
    }

    private void Restart()
    {
        if (spawning != null) StopCoroutine(spawning);

        startPosition = transform.position;
        spawning = StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        float previousY = startPosition.y;

        for (int i = 0; i < maxPlatforms; i++)
        {
            yield return new WaitForSeconds(spawnDelay);

            float nextY = previousY + Random.Range(minGap, maxGap);

            // Stop if the next platform would touch or pass through a tagged object
            if (IsBlocked(previousY, nextY)) yield break;

            OneWayPlatform platform = Instantiate(platformPrefab, startPosition, platformPrefab.transform.rotation);
            if (leafColors.Length > 0)
            {
                platform.GetComponentInChildren<SpriteRenderer>().color =
                    leafColors[Random.Range(0, leafColors.Length)];
            }

            platform.ShootTo(nextY, shootSpeed);

            previousY = nextY;
        }
    }

    // Sweeps a box the size of the platform from the previous height to the next
    private bool IsBlocked(float fromY, float toY)
    {
        // Measure the sprite, not the prefab's collider
        SpriteRenderer sr = platformPrefab.GetComponentInChildren<SpriteRenderer>();
        Vector3 scale = sr.transform.lossyScale;

        Vector2 size = Vector2.Scale(sr.sprite.bounds.size,
            new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y)));
        Vector2 offset = sr.transform.TransformPoint(sr.sprite.bounds.center) - platformPrefab.transform.position;
        Vector2 origin = new Vector2(startPosition.x, fromY) + offset;

        foreach (RaycastHit2D hit in Physics2D.BoxCastAll(origin, size, 0f, Vector2.up, toY - fromY))
        {
            if (hit.collider.CompareTag(stopTag)) return true;
        }

        return false;
    }
}