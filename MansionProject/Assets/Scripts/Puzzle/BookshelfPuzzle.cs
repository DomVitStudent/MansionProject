using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BookshelfPuzzle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    [SerializeField] private Button[] correctOrder;
    [SerializeField] public UnityEvent OnComplete; 
    private bool isSolved;
    private List<Button> pressedButtons = new List<Button>();
    public void OnButtonPressed(Button clickedButton)
    {
        if (isSolved) return;

        clickedButton.interactable = false;
        pressedButtons.Add(clickedButton);

        if (pressedButtons.Count < correctOrder.Length) return;

        for (int i = 0; i < pressedButtons.Count; i++)
        {
            if (pressedButtons[i] != correctOrder[i])
            {
               ResetPuzzle();
                Debug.Log("Fel");
                return; 
            }
        }
        isSolved = true;
        Debug.Log("you win!!");
        OnComplete.Invoke();
    } 

    private void ResetPuzzle()
    {
        foreach (Button btn in  pressedButtons)
        {
            btn.interactable = true;
        }

        pressedButtons.Clear();
    }
}
