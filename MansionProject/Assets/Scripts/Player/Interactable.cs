using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events; 



public class Interactable : MonoBehaviour //gjord av edward
{
    public List<string> interactDialogue;

    public static Action<List<string>> OnStart;
    public UnityEvent OnInteract;

    [SerializeField] private bool playDialogueOnce;

    private bool interacted = false;


    public void Interact()
    {
        if (interactDialogue != null && interactDialogue.Count > 0 ) //bug restart dialogue om vi trycker på E, dialog slutar aldrig
        { 
            if (!interacted)
            {
                OnStart?.Invoke(interactDialogue);
            } 
            
            if (playDialogueOnce)
            {
                interacted = true;
            }
           
        }
        OnInteract.Invoke();
    } 
}
