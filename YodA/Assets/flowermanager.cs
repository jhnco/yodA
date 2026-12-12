
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class flowermanager : MonoBehaviour
{
    // Set this from any script: ObjectDialogue.gotLeafs = true;
    // When true, the object says the "Got Leafs Lines" instead, then calls PLACEHOLDER().
    public static bool gotLeafs = false;

    [Header("References")]
    [SerializeField] TMP_Text speechText;

    [Header("Dialogue")]
    [Tooltip("Normal dialogue. Each element is one line, shown in order.")]
    [TextArea(2, 5)]
    [SerializeField] string[] lines;

    [Tooltip("Dialogue used instead when gotLeafs is true.")]
    [TextArea(2, 5)]
    [SerializeField] string[] gotLeafsLines;

    [Tooltip("If on, the dialogue only plays the first time the player enters.")]
    [SerializeField] bool talkOnlyOnce = false;

    [Header("Timing")]
    [Tooltip("Seconds before input is accepted (also stops the key that started the talk from skipping line 1).")]
    [SerializeField] float keyDelay = 0.5f;

    [Tooltip("Maximum time each line stays visible if no key is pressed.")]
    [SerializeField] float textDuration = 3f;

    [Tooltip("Seconds to wait after the last line before clearing the text and giving control back.")]
    [SerializeField] float endDelay = 0.2f;

    [Header("Player")]
    [Tooltip("Freeze the player while this object is talking.")]
    [SerializeField] bool freezePlayer = true;

    [Header("Events")]
    public UnityEvent onTalkStart;
    public UnityEvent onTalkEnd;

    public bool isTalking { get; private set; }
    public bool hasTalked { get; private set; }

    PlayerMovement playerMovement;


    [SerializeField] GameObject particles;
    [SerializeField] float transitionDelay = 2f;

    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (speechText != null)
            speechText.text = "";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        StartTalk();
    }

    /// <summary>Starts the dialogue. Can also be called from other scripts or UnityEvents.</summary>
    public void StartTalk()
    {
        if (isTalking || speechText == null)
            return;

        if (talkOnlyOnce && hasTalked)
            return;

        string[] current = gotLeafs ? gotLeafsLines : lines;

        if (current == null || current.Length == 0)
            return;

        StartCoroutine(Talk(current, gotLeafs));
    }

    IEnumerator Talk(string[] currentLines, bool leafTalk)
    {
        isTalking = true;
        hasTalked = true;

        if (freezePlayer && playerMovement != null)
            playerMovement.SetCanMove(false);

        onTalkStart?.Invoke();

        foreach (string line in currentLines)
        {
            speechText.text = line;
            yield return WaitForKey();
        }

        yield return new WaitForSeconds(endDelay);

        speechText.text = "";

        if (freezePlayer && playerMovement != null)
            playerMovement.SetCanMove(true);

        isTalking = false;
        onTalkEnd?.Invoke();

        // After the leaf dialogue is finished
        if (leafTalk)
            PLACEHOLDER();
    }

    void PLACEHOLDER()
    {
        Destroy(particles);
        GetComponent<ridesAnimationManager>().ChangeAnimationState("flower healing");
        StartCoroutine(StartTransitionAfterDelay());
    }

    IEnumerator StartTransitionAfterDelay()
    {
        yield return new WaitForSeconds(transitionDelay);

        if (TryGetComponent(out SceneTransitionStandalone transition))
            transition.StartTransition();
    }
    // Ignores input for keyDelay seconds, then waits for a NEW key press (or until textDuration runs out).
    IEnumerator WaitForKey()
    {
        yield return new WaitForSeconds(keyDelay);

        float elapsedTime = keyDelay;

        while (elapsedTime < textDuration)
        {
            if (Input.anyKeyDown)
                yield break;

            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}