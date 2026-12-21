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

    [Header("Outline Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float outlineThickness = 0.005f;

    private void Awake()
    {
        SetHighlight(false);
    }

    public void SetHighlight(bool active)
    {
        if (spriteRenderer == null) return;
        Debug.Log("Setting highlight to:" + active.ToString());
        float targetThickness = active ? outlineThickness : 0f;
        spriteRenderer.material.SetFloat("_Thickness", targetThickness);
    }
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
