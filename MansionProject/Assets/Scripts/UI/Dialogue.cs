using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.UI;


public class Dialogue : MonoBehaviour
{
    public static Dialogue instance { get; private set; }

    [Header("Dialogue settings")]
    [SerializeField] private GameObject dialogueHolder;
    [SerializeField] private Image portraitImage; 

    public static bool IsActive { get; private set; }
    private DialogueLine[] currentLines;
    private int currentIndex = 0;

    public static Action OnDialogueStart;
    public static Action OnDialogueEnd;

    public static Action<string> OnDialogueEvent;

    [Header("Typewriter effect")]
    private AudioSource audioSource;
    [SerializeField] private float charactersPerSecond = 20f;
    private Coroutine _typingCoroutine;

    [SerializeField] private TextMeshProUGUI TextBox;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // Note: Make sure Interactable.OnStart also passes ConversationData!
        Interactable.OnStart += StartDialogue;
        audioSource = GetComponent<AudioSource>();
        dialogueHolder.SetActive(false);
    }

    // Updated to accept ConversationData
    public void StartDialogue(ConversationData conversation)
    {
        if (conversation == null || conversation.lines.Length == 0) return;

        IsActive = true;
        currentIndex = 0;
        dialogueHolder.SetActive(true);

        OnDialogueStart?.Invoke();
        currentLines = conversation.lines;
        ShowLine(currentLines[currentIndex]);
    }

    public void NextDialogue()
    {
        DialogueLine finishedLine = currentLines[currentIndex];

    

        if (currentIndex < currentLines.Length - 1)
        {
            currentIndex++;
            ShowLine(currentLines[currentIndex]);
        }
        else
        {
            StartCoroutine(EndDialogueRoutine());
        }

        if (finishedLine.eventID != "")
        {
            OnDialogueEvent?.Invoke(finishedLine.eventID);
        }
    }

    private IEnumerator EndDialogueRoutine()
    {
        currentIndex = 0;
        IsActive = false;
        dialogueHolder.SetActive(false);

        yield return null;

        OnDialogueEnd?.Invoke();
    }

    public void ClearDialogue()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        bool wasActive = IsActive; 
        currentIndex = 0;
        IsActive = false;
        currentLines = null;

        if (wasActive)
        {
            OnDialogueEnd?.Invoke();
        }
    }

    private void ShowLine(DialogueLine line)
    {
        if (_typingCoroutine != null)
            StopCoroutine(_typingCoroutine);

      

        if (portraitImage != null)
        {
            if (line.portrait != null)
            {
                portraitImage.sprite = line.portrait;
                portraitImage.gameObject.SetActive(true);
            }
            else
            {
                portraitImage.gameObject.SetActive(false);
            }
        }

        TextBox.text = line.dialogueText;
        TextBox.maxVisibleCharacters = 0;
        TextBox.ForceMeshUpdate();

        _typingCoroutine = StartCoroutine(TypeText());
    }

    public void SkipDialogue()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        TextBox.maxVisibleCharacters = TextBox.textInfo.characterCount;
    }

    private IEnumerator TypeText()
    {
        int totalCharacters = TextBox.textInfo.characterCount;
        float delay = 1f / charactersPerSecond;

        for (int i = 0; i < totalCharacters; i++)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.Play();
            TextBox.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(delay);
        }

        TextBox.maxVisibleCharacters = totalCharacters;
        _typingCoroutine = null;
    }

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Mouse0)) && IsActive )
        {
            if (_typingCoroutine != null)
            {
                SkipDialogue();
            }
            else
            {
                NextDialogue();
            }
        }
    }

    private void OnDestroy()
    {
        ClearDialogue();
        Interactable.OnStart -= StartDialogue;
    }
}
