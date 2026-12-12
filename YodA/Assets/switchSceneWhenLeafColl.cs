
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class switchSceneWhenLeafColl : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] float startDelay = 0.5f;

    LeafPickup leafPickup;
    bool transitionStarted = false;

    void Update()
    {
        if (transitionStarted) return;

        if (leafPickup == null)
            leafPickup = FindFirstObjectByType<LeafPickup>();

        if (leafPickup != null && leafPickup.collected)
        {
            transitionStarted = true;

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' can't be loaded. Check the name and the build scene list.");
                return;
            }

            StartCoroutine(StartTransition());
        }
    }

    IEnumerator StartTransition()
    {
        yield return new WaitForSeconds(startDelay);

        // Separate object, so it survives the scene change
        new GameObject("SceneTransition").AddComponent<SceneTransition>().Play(sceneName);
    }
}

// The screen gets yanked backwards into darkness, then the new scene fades in
public class SceneTransition : MonoBehaviour
{
    const int Copies = 6;          // main image + trailing ghosts
    const float Duration = 1.1f;   // length of the suck
    const float Lag = 0.05f;       // delay between ghosts
    const float Spin = 25f;        // degrees, set to 0 for no twist
    const float FadeIn = 0.6f;

    public void Play(string sceneName)
    {
        DontDestroyOnLoad(gameObject);
        StartCoroutine(Run(sceneName));
    }

    IEnumerator Run(string sceneName)
    {
        // Grab what's on screen right now
        yield return new WaitForEndOfFrame();
        Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        Image black = CreateFullScreen<Image>("Black");
        black.color = Color.black;

        // Created back to front, so copies[0] is drawn on top
        RawImage[] copies = new RawImage[Copies];
        for (int i = Copies - 1; i >= 0; i--)
        {
            copies[i] = CreateFullScreen<RawImage>("Copy");
            copies[i].texture = shot;
        }

        float time = 0f;
        while (time < Duration + Lag * Copies)
        {
            time += Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            for (int i = 0; i < Copies; i++)
            {
                float p = Mathf.Clamp01((time - i * Lag) / Duration);

                // Small push forward first, then an accelerating pull back
                float pull = Mathf.Clamp01((p - 0.2f) / 0.8f);
                float scale = p < 0.2f
                    ? Mathf.Lerp(1f, 1.1f, Mathf.SmoothStep(0f, 1f, p / 0.2f))
                    : Mathf.Lerp(1.1f, 0f, pull * pull * pull);

                float light = 1f - pull * pull * pull * pull;

                copies[i].rectTransform.localScale = Vector3.one * scale;
                copies[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, Spin * pull * pull);
                copies[i].color = new Color(light, light, light, i == 0 ? 1f : 0.35f);
            }

            yield return null;
        }

        foreach (RawImage copy in copies)
            Destroy(copy.gameObject);
        Destroy(shot);

        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null;

        for (float t = 0f; t < FadeIn; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
        {
            black.color = new Color(0f, 0f, 0f, 1f - t / FadeIn);
            yield return null;
        }

        Destroy(gameObject);
    }

    T CreateFullScreen<T>(string name) where T : Graphic
    {
        T graphic = new GameObject(name).AddComponent<T>();

        RectTransform rect = graphic.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        return graphic;
    }
}
