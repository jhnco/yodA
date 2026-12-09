using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Manages the "Pressure Floor" survival level:
/// - runs the 2 minute countdown
/// - removes random tiles in rounds that get faster and bigger over time
/// - detects win (time runs out) and lose (player falls)
/// </summary>
public class PressureFloorManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The player object (used to detect falling)")]
    public Transform player;

    [Tooltip("Parent object that contains all the floor tiles")]
    public Transform tilesParent;

    [Header("Level Settings")]
    [Tooltip("How long the player must survive, in seconds (120 = 2 minutes)")]
    public float levelDuration = 120f;

    [Tooltip("If the player's Y position goes below this, they lose")]
    public float fallHeight = -5f;

    [Header("Difficulty: Time Between Rounds (seconds)")]
    [Tooltip("Time between rounds at the START of the level (slow)")]
    public float startInterval = 4f;

    [Tooltip("Time between rounds at the END of the level (fast)")]
    public float endInterval = 1.2f;

    [Header("Difficulty: Tiles Removed Per Round")]
    [Tooltip("Tiles removed per round at the START of the level")]
    public int startTilesPerRound = 1;

    [Tooltip("Tiles removed per round at the END of the level")]
    public int endTilesPerRound = 4;

    [Header("Tile Warning")]
    [Tooltip("Seconds a box flashes before it disappears")]
    public float warningTime = 1f;

    [Tooltip("Seconds before a vanished box comes back (0 = never comes back)")]
    public float respawnTime = 4f;

    [Header("UI")]
    [Tooltip("Text that shows the remaining time")]
    public TMP_Text timerText;

    [Tooltip("Text that shows the victory / game over message")]
    public TMP_Text messageText;

    [Header("After Game Over")]
    [Tooltip("Seconds before the level restarts after losing. Set to 0 to disable.")]
    public float restartDelay = 3f;

    // ----- Private variables -----
    private List<FloorTile> allTiles = new List<FloorTile>(); // Every tile in the level
    private float elapsedTime;       // How long the player has survived
    private float nextRoundTimer;    // Countdown until the next tiles disappear
    private bool levelEnded;         // True once the player has won or lost
    private Rigidbody2D playerBody;  // The player's Rigidbody2D (kept awake so they can fall)

    public bool beatenLevel = false;

    private void Start()
    {
        // Collect every FloorTile that is a child of tilesParent
        FloorTile[] found = tilesParent.GetComponentsInChildren<FloorTile>();
        allTiles.AddRange(found);

        // Find the player's Rigidbody2D (if they have one)
        playerBody = player.GetComponent<Rigidbody2D>();
        if (playerBody == null) playerBody = player.GetComponentInParent<Rigidbody2D>();

        // Hide the message at the start
        if (messageText != null) messageText.text = "";

        // Wait one full interval before the first round
        nextRoundTimer = startInterval;
    }

    private void Update()
    {
        if (levelEnded) return; // Do nothing once the level is over

        // 0. Keep the player's physics awake. A sleeping Rigidbody does not
        //    notice that the box under it disappeared, so it would float in the air.
        if (playerBody != null) playerBody.WakeUp();

        // 1. Update the survival time
        elapsedTime += Time.deltaTime;
        UpdateTimerDisplay();

        // 2. Check if the player fell off the floor
        if (player.position.y < fallHeight)
        {
            LoseLevel();
            return;
        }

        // 3. Check if the player survived long enough
        if (elapsedTime >= levelDuration)
        {
            WinLevel();
            return;
        }

        // 4. Count down to the next tile-removal round
        nextRoundTimer -= Time.deltaTime;
        if (nextRoundTimer <= 0f)
        {
            RemoveRandomTiles(GetCurrentTilesPerRound());
            nextRoundTimer = GetCurrentInterval(); // Restart the countdown
        }
    }

    // ---------------------------------------------------------------
    // DIFFICULTY
    // ---------------------------------------------------------------

    /// <summary>Returns a number from 0 (level start) to 1 (level end).</summary>
    private float GetProgress()
    {
        return Mathf.Clamp01(elapsedTime / levelDuration);
    }

    /// <summary>Time between rounds now. Shrinks smoothly as the level goes on.</summary>
    private float GetCurrentInterval()
    {
        return Mathf.Lerp(startInterval, endInterval, GetProgress());
    }

    /// <summary>Tiles removed per round now. Grows smoothly as the level goes on.</summary>
    private int GetCurrentTilesPerRound()
    {
        float value = Mathf.Lerp(startTilesPerRound, endTilesPerRound, GetProgress());
        return Mathf.RoundToInt(value);
    }

    // ---------------------------------------------------------------
    // TILE REMOVAL
    // ---------------------------------------------------------------

    /// <summary>Picks 'count' random tiles that still exist and makes them disappear.</summary>
    private void RemoveRandomTiles(int count)
    {
        // Make a list of tiles that are still solid
        List<FloorTile> available = new List<FloorTile>();
        foreach (FloorTile tile in allTiles)
        {
            if (tile.IsAvailable) available.Add(tile);
        }

        // Remove random tiles from that list
        for (int i = 0; i < count && available.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, available.Count);
            available[randomIndex].Disappear(warningTime, respawnTime);
            available.RemoveAt(randomIndex); // Don't pick the same tile twice
        }
    }

    // ---------------------------------------------------------------
    // UI
    // ---------------------------------------------------------------

    /// <summary>Shows the time left as M:SS (for example 1:45).</summary>
    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        float remaining = Mathf.Max(0f, levelDuration - elapsedTime);
        int minutes = Mathf.FloorToInt(remaining / 60f);
        int seconds = Mathf.CeilToInt(remaining % 60f);

        // CeilToInt can give 60, so fix that edge case
        if (seconds == 60)
        {
            seconds = 0;
            minutes += 1;
        }

        timerText.text = minutes + ":" + seconds.ToString("00");
    }

    // ---------------------------------------------------------------
    // WIN / LOSE
    // ---------------------------------------------------------------

    private void WinLevel()
    {
        levelEnded = true;
        beatenLevel = true;
        if (timerText != null) timerText.text = "0:00";
        if (messageText != null) messageText.text = "VICTORY!\nYou survived!";
        Debug.Log("Player won!");
        // TODO: load the next level here, e.g. SceneManager.LoadScene("NextLevel");
    }

    private void LoseLevel()
    {
        levelEnded = true;
        if (messageText != null) messageText.text = "GAME OVER\nYou fell!";
        Debug.Log("Player lost!");

        if (restartDelay > 0f)
        {
            Invoke(nameof(RestartLevel), restartDelay);
        }
    }

    /// <summary>Reloads the current scene. Can also be hooked to a UI Button.</summary>
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
