using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events; 



public class Interactable : MonoBehaviour //gjord av edward
{
    public ConversationData interactDialogue;

    public static Action<ConversationData> OnStart;
    public UnityEvent OnInteract;

    [SerializeField] private bool playDialogueOnce;

    private bool interacted = false;


    public void Interact()
    {
        if (interactDialogue != null) 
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
        Debug.Log("Interacted");
    } 
}
