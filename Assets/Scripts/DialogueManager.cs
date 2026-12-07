using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private float typingSpeed = 0.05f;

    [SerializeField] private bool PlayerSpeakingFirst;

    [Header("Dialogue TMP Text")]
    [SerializeField] private TextMeshProUGUI MCDialogueText;
    [SerializeField] private TextMeshProUGUI KawanMCDialogueText;
    [SerializeField] private TextMeshProUGUI NaratorDialogueText;

    [Header("Dialogue Buttons")]
    [SerializeField] private GameObject MCContinueButton;
    [SerializeField] private GameObject KawanMCContinueButton;
    [SerializeField] private GameObject NaratorContinueButton;

    [Header("Animations Controllers")]
    [SerializeField] private Animator MCSpeechBubbleAnimator;
    [SerializeField] private Animator KawanMCSpeechBubbleAnimator;

    [Header("UIAudioSource")]
    [SerializeField] private AudioSource UIAudioSource;

    [Header("Dialogue Sentences")]
    [TextArea]
    [SerializeField] private string[] MCDialogueSentences;
    [TextArea]
    [SerializeField] private string[] KawanMCDialogueSentences;
    [TextArea]
    [SerializeField] private string[] NaratorDialogueSentences;

    [Header("After The Dialogue")]
    [Tooltip("Scene to load once the last line has been read. Leave empty to stay in this scene.")]
    [SerializeField] private string nextSceneName;
    [Tooltip("Seconds to wait before loading, so the closing bubble animation can play.")]
    [SerializeField] private float delayBeforeNextScene = 0.8f;
    [Tooltip("Extra things to do when the dialogue ends (optional).")]
    [SerializeField] private UnityEvent onDialogueFinished;

    private bool dialogueStarted;
    private bool dialogueFinished;

    private int MCIndex;
    private int KawanMCIndex;
    private int NaratorIndex;

    private float speechBubbleAnimationDelay = 0.6f;

    private void Start()
    {
        Time.timeScale = 1f;

        StartCoroutine(StartDialogue());
    }

    private void Update()
    {
        if (MCContinueButton.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                TriggerContinueKawanMCDialogue();
            }
        }

        if (KawanMCContinueButton.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                TriggerContinueMCDialogue();
            }
        }
    }

    public IEnumerator StartDialogue()
    {
        if (PlayerSpeakingFirst)
        {
            MCSpeechBubbleAnimator.SetTrigger("Open");

            yield return new WaitForSeconds(speechBubbleAnimationDelay);
            StartCoroutine(TypeMCDialogue());
        }
        else
        {
            KawanMCSpeechBubbleAnimator.SetTrigger("Open");

            yield return new WaitForSeconds(speechBubbleAnimationDelay);
            StartCoroutine(TypeKawanMCDialogue());
        }
    }

    private IEnumerator TypeMCDialogue()
    {
        foreach (char letter in MCDialogueSentences[MCIndex].ToCharArray())
        {
            MCDialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        MCContinueButton.SetActive(true);

    }

    private IEnumerator TypeKawanMCDialogue()
    {
        foreach (char letter in KawanMCDialogueSentences[KawanMCIndex].ToCharArray())
        {
            KawanMCDialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        KawanMCContinueButton.SetActive(true);

    }

    private IEnumerator TypeNaratorDialogue()
    {
        foreach (char letter in NaratorDialogueSentences[NaratorIndex].ToCharArray())
        {
            NaratorDialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        NaratorContinueButton.SetActive(true);

    }

    private IEnumerator ContinueMCDialogue()
    {
        KawanMCDialogueText.text = string.Empty;

        KawanMCSpeechBubbleAnimator.SetTrigger("Close");

        yield return new WaitForSeconds(speechBubbleAnimationDelay);

        MCDialogueText.text = string.Empty;

        MCSpeechBubbleAnimator.SetTrigger("Open");

        yield return new WaitForSeconds(speechBubbleAnimationDelay);

        if (dialogueStarted)
        {
            MCIndex++;
        }
        else
        {
            dialogueStarted = true;
        }
        StartCoroutine(TypeMCDialogue());
    }

    private IEnumerator ContinueKawanMCDialogue()
    {
        MCDialogueText.text = string.Empty;

        MCSpeechBubbleAnimator.SetTrigger("Close");

        yield return new WaitForSeconds(speechBubbleAnimationDelay);

        KawanMCDialogueText.text = string.Empty;

        KawanMCSpeechBubbleAnimator.SetTrigger("Open");

        yield return new WaitForSeconds(speechBubbleAnimationDelay);

        if (dialogueStarted)
        {
            KawanMCIndex++;
        }

        else
        {
            dialogueStarted = true;
        }
        StartCoroutine(TypeKawanMCDialogue());
    }

    public void ContinueNaratorDialogue()
    {
        if (NaratorDialogueSentences == null || NaratorDialogueSentences.Length == 0) return;

        if (!dialogueStarted)
        {
            dialogueStarted = true; // first call: show line 0
        }
        else if (NaratorIndex < NaratorDialogueSentences.Length - 1)
        {
            NaratorIndex++;
        }
        else
        {
            // Already on the last line: the dialogue is over.
            FinishDialogue();
            return;
        }

        NaratorDialogueText.text = string.Empty;
        StartCoroutine(TypeNaratorDialogue());
    }

    public void TriggerContinueMCDialogue()
    {
        UIAudioSource.Play();

        KawanMCContinueButton.SetActive(false);
        if (MCIndex >= MCDialogueSentences.Length - 1)
        {
            KawanMCDialogueText.text = string.Empty;

            KawanMCSpeechBubbleAnimator.SetTrigger("Close");
            FinishDialogue();
        }
        else
        {
            StartCoroutine(ContinueMCDialogue());
        }
    }

    public void TriggerContinueKawanMCDialogue()
    {
        UIAudioSource.Play();

        MCContinueButton.SetActive(false);
        if (KawanMCIndex >= KawanMCDialogueSentences.Length - 1)
        {
            MCDialogueText.text = string.Empty;

            MCSpeechBubbleAnimator.SetTrigger("Close");
            FinishDialogue();
        }
        else
        {
            StartCoroutine(ContinueKawanMCDialogue());
        }
    }

    private void FinishDialogue()
    {
        if (dialogueFinished) return;
        dialogueFinished = true;

        onDialogueFinished?.Invoke();

        if (!string.IsNullOrEmpty(nextSceneName))
            StartCoroutine(LoadNextSceneAfterDelay());
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeNextScene);
        SceneManager.LoadScene(nextSceneName);
    }
}