using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelView : MonoBehaviour
{
    public static Action OnPanelOpen;
    public static Action OnPanelClose;
    public static PanelView ActivePuzzle { get; private set; }
    [SerializeField] private Button closeButton;

    private void OnEnable()
    {
        ActivePuzzle = this;
        OnPanelOpen?.Invoke();
    }

    private void OnDisable()
    {
        if (ActivePuzzle == this)
        {
            ActivePuzzle = null;
            OnPanelClose?.Invoke();
        }
    }

    public void Close()
    {
        if (closeButton != null)
        {
            closeButton.onClick.Invoke();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
