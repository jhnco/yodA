using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Put this on a UI object (Image, TMP text, etc.) on a Canvas.
// Clicking it with the mouse restarts the game.
// Needs: an EventSystem in the scene, a GraphicRaycaster on the Canvas,
// and "Raycast Target" ticked on the object's Image / Text.
public class PlayAgain : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Build index of the scene to load (0 = first scene in Build Settings).")]
    [SerializeField] int sceneToLoad = 0;

    public void OnPointerClick(PointerEventData eventData)
    {
        PlayAgainButton();
    }

    // Also public, so it still works from a UI Button's OnClick
    public void PlayAgainButton()
    {
        // Reset static variables so the new run starts fresh
        flowermanager.gotLeafs = false;

        SceneManager.LoadScene(sceneToLoad);
    }
}