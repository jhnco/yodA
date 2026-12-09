using System.Collections;
using UnityEngine;

/// <summary>
/// Put this on every box in the row.
/// When told to disappear, the box flashes a warning color,
/// then vanishes (no collider, no visuals) and optionally comes back later.
/// </summary>
public class FloorTile : MonoBehaviour
{
    [Header("Warning Effect")]
    [Tooltip("Color the box turns just before it disappears")]
    public Color warningColor = Color.red;

    private Renderer tileRenderer;     // Used to change color and hide the box
    private Collider tileCollider;     // Turned off so the player falls through
    private Color originalColor;       // The box's normal color
    private bool isBusy;               // True while flashing or while gone

    /// <summary>True if the box is solid and not about to vanish.</summary>
    public bool IsAvailable
    {
        get { return !isBusy; }
    }

    private void Awake()
    {
        tileRenderer = GetComponent<Renderer>();
        tileCollider = GetComponent<Collider>();
        if (tileRenderer != null) originalColor = tileRenderer.material.color;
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
        if (tileRenderer != null) tileRenderer.material.color = warningColor;
        yield return new WaitForSeconds(warningTime);

        // 2. Hide the box and remove its collider (we don't use SetActive,
        //    because a disabled object can't run its own coroutine)
        SetSolid(false);

        // 3. Wait, then bring it back (if respawning is enabled)
        if (respawnTime > 0f)
        {
            yield return new WaitForSeconds(respawnTime);
            if (tileRenderer != null) tileRenderer.material.color = originalColor;
            SetSolid(true);
            isBusy = false;
        }
    }

    /// <summary>Turns the box's visuals and collider on or off together.</summary>
    private void SetSolid(bool solid)
    {
        if (tileRenderer != null) tileRenderer.enabled = solid;
        if (tileCollider != null) tileCollider.enabled = solid;
    }
}
