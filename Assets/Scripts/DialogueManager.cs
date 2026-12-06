using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

    [Header("Dialogue Sentences")]
    [TextArea]
    [SerializeField] private string[] MCDialogueSentences;
    [TextArea]
    [SerializeField] private string[] KawanMCDialogueSentences;
    [TextArea]
    [SerializeField] private string[] NaratorDialogueSentences;

    private int MCIndex;
    private int KawanMCIndex;
    private int NaratorIndex;

    private void Start()
    {
        StartDialogue(); 
    }

    public void StartDialogue()
    {
        if (PlayerSpeakingFirst)
        {
            StartCoroutine(TypeMCDialogue());
        }
        else
        {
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
}
