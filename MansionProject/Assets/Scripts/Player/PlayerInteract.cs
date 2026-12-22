using UnityEngine;
using UnityEngine.Events;

public class PlayerInteract : MonoBehaviour
{
    private static KeyCode InteractKey = KeyCode.Mouse0;
    [SerializeField] private int interactLocks = 0;

    private Interactable currentTarget;

    public UnityEvent OnPlayerEnter;
    public UnityEvent OnPlayerExit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    private void OnEnable()
    { 
        interactLocks = 0;
        Dialogue.OnDialogueStart += DisableInteraction;
        Dialogue.OnDialogueEnd += EnableInteraction;
        PanelView.OnPanelOpen += DisableInteraction;
        PanelView.OnPanelClose += EnableInteraction;
    }
    private void OnDisable()
    {
        Dialogue.OnDialogueStart -= DisableInteraction;
        Dialogue.OnDialogueEnd -= EnableInteraction;
        PanelView.OnPanelOpen -= DisableInteraction;
        PanelView.OnPanelClose -= EnableInteraction;
    }
    /*
    private void Update()
    {
        if (Input.GetKeyDown(InteractKey) && currentTarget != null && interactLocks <= 0 && !Dialogue.IsActive)
        {
            currentTarget.Interact();
        }
    } 
    */
    public void Interact()
    {
        if (currentTarget != null && interactLocks <= 0 && !Dialogue.IsActive)
        {
            currentTarget.Interact();
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (currentTarget == null && collision.TryGetComponent(out Interactable interactable))
        {
            currentTarget = interactable;
            currentTarget.SetHighlight(true);
            OnPlayerEnter.Invoke();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (currentTarget != null && collision.gameObject == currentTarget.gameObject)
        {
            currentTarget.SetHighlight(false);
            currentTarget = null;
        
            OnPlayerExit.Invoke();
        }
    }
    public void DisableInteraction()
    {
        interactLocks++;
    }


    public void EnableInteraction() => interactLocks--; 
}
