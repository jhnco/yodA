
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class SwitchSceneWhenVideoOver : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string sceneName;

    private void OnEnable()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        flowermanager.gotLeafs = true;
        SceneManager.LoadScene(sceneName);
    }
}