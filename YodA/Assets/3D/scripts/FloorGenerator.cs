using UnityEngine;

/// <summary>
/// OPTIONAL helper: builds a single row of boxes along the X axis
/// (perfect for a 2.5D side-view level).
/// Put this on the same object you use as the tiles parent.
/// </summary>
public class FloorGenerator : MonoBehaviour
{
    [Tooltip("Your box prefab (a Cube with the FloorTile script)")]
    public GameObject tilePrefab;

    [Tooltip("How many boxes in the row")]
    public int tileCount = 12;

    [Tooltip("Width of one box (match the prefab's X scale)")]
    public float tileWidth = 2f;

    [Tooltip("Gap between boxes (0 = touching)")]
    public float gap = 0.1f;

    // Awake runs BEFORE the manager's Start, so the boxes exist when it looks for them
    private void Awake()
    {
        if (tilePrefab == null) return;

        float step = tileWidth + gap;
        float offsetX = (tileCount - 1) * step / 2f; // Centers the row on this object

        for (int i = 0; i < tileCount; i++)
        {
            GameObject tile = Instantiate(tilePrefab, transform);
            tile.transform.localPosition = new Vector3(i * step - offsetX, 0f, 0f);
            tile.name = "Tile_" + i;
        }
    }
}
