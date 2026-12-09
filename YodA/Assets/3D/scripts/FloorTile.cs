using System.Collections;
using UnityEngine;

/// <summary>
/// Put this on every box in the row.
/// Works with a 3D Cube (mesh) that uses a 2D collider so the 2D player can stand on it.
/// When told to disappear, the box flashes a warning color,
/// then vanishes (no visuals, no collider) and optionally comes back later.
/// </summary>
public class FloorTile : MonoBehaviour
{
    [Header("Warning Effect")]
    [Tooltip("Color the box turns just before it disappears")]
    public Color warningColor = Color.red;

    private Renderer tileRenderer;     // The cube's visuals (MeshRenderer)
    private Collider2D tileCollider2D; // What the 2D player actually stands on
    private Collider tileCollider3D;   // Optional 3D collider (turned off too, if present)
    private Color originalColor;       // The box's normal color
    private bool isBusy;               // True while flashing or while gone

    /// <summary>True if the box is solid and not about to vanish.</summary>
    public bool IsAvailable
    {
        get { return !isBusy; }
    }

    private void Awake()
    {
        tileRenderer = GetComponentInChildren<Renderer>();
        tileCollider2D = GetComponent<Collider2D>();
        tileCollider3D = GetComponent<Collider>();

        if (tileRenderer != null) originalColor = GetColor();
    }

    /// <summary>
    /// Called by the manager. Warns, hides the box, then brings it back
    /// after respawnTime seconds (use 0 to never bring it back).
    /// </summary>
    public void Disappear(float warningTime, float respawnTime)
    {
        if (!IsAvailable) return;
        StartCoroutine(DisappearRoutine(warningTime, respawnTime));
    }

    private IEnumerator DisappearRoutine(float warningTime, float respawnTime)
    {
        isBusy = true;

        // 1. Flash the warning color
        SetColor(warningColor);
        yield return new WaitForSeconds(warningTime);

        // 2. Hide the box and turn off its colliders so the player falls
        SetSolid(false);

        // 3. Wait, then bring it back (if respawning is enabled)
        if (respawnTime > 0f)
        {
            yield return new WaitForSeconds(respawnTime);
            SetColor(originalColor);
            SetSolid(true);
            isBusy = false;
        }
    }

    /// <summary>Turns the box's visuals and colliders on or off together.</summary>
    private void SetSolid(bool solid)
    {
        if (tileRenderer != null) tileRenderer.enabled = solid;
        if (tileCollider2D != null) tileCollider2D.enabled = solid;
        if (tileCollider3D != null) tileCollider3D.enabled = solid;
    }

    // ---- Small color helpers (work for 3D meshes and sprites) ----

    private Color GetColor()
    {
        SpriteRenderer sprite = tileRenderer as SpriteRenderer;
        return sprite != null ? sprite.color : tileRenderer.material.color;
    }

    private void SetColor(Color color)
    {
        if (tileRenderer == null) return;

        SpriteRenderer sprite = tileRenderer as SpriteRenderer;
        if (sprite != null) sprite.color = color;
        else tileRenderer.material.color = color;
    }
}
