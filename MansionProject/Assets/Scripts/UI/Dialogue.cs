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

    public static bool IsActive { get; private set; } //kanske subscribe funktion att stänga av och på med våra events
    private List<string> dialogueList;
    private int currentIndex = 0;
    [SerializeField] private bool isCutscene = false;


    public static Action OnDialogueStart;
    public static Action OnDialogueEnd;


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
        Interactable.OnStart += StartDialogue;
        audioSource = GetComponent<AudioSource>();
        dialogueHolder.SetActive(false);
    }

    public void StartDialogue(List<string> dialogue)
    {
        IsActive = true;
        dialogueHolder.SetActive(true);
    
        OnDialogueStart?.Invoke();
        dialogueList = dialogue;
        ShowText(dialogueList[currentIndex]);
    }

    public void NextDialogue()
    { 
        if (currentIndex < dialogueList.Count -1)
        {
            currentIndex++;
            ShowText(dialogueList[currentIndex]); 
         
        } 
        else
        {
            StartCoroutine(EndDialogueRoutine());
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
        currentIndex = 0;
        IsActive = false;
        dialogueList?.Clear();
        OnDialogueEnd?.Invoke();
    }
    public void InteractDialogue(string Text )
    {
        Debug.Log("Starting dialog");
        List<string> dialouge = Text.Split(" : ").ToList(); 
        StartDialogue(dialouge);
    }
    private void ShowText(string text) //typewriter effect: https://blog.febucci.com/2026/05/how-to-make-a-typewriter-effect-in-unity-with-textmeshpro/
    { 
    
        if (_typingCoroutine != null)
            StopCoroutine(_typingCoroutine);


        TextBox.text = text;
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

        // Ensure everything is visible at the end
        TextBox.maxVisibleCharacters = totalCharacters;
        _typingCoroutine = null;
    }
  
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsActive && !isCutscene ||  Input.GetKeyDown(KeyCode.Mouse0) && IsActive && !isCutscene)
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
