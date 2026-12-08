using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CloseButton : MonoBehaviour
{
   [SerializeField] private Button button;


    private void Awake()
    {
        Dialogue.OnDialogueStart += DisableButton; 
        Dialogue.OnDialogueEnd += EnableButton;
    }
    private void OnEnable()
    { 
        if (Dialogue.IsActive)
        {
           DisableButton();
        } 
        else
        {
            EnableButton();
        }
    }

    private void DisableButton()
    {
        Debug.Log("disabling button");

        button.interactable = false; 

    } 
    private void EnableButton()
    {
        Debug.Log("enabling button");

        button.interactable =true; 

    } 
    /*
    private void OnDestroy()
    {
        Dialogue.OnDialogueStart -= DisableButton;
        Dialogue.OnDialogueEnd -= DisableButton;
    } 
    */
}
