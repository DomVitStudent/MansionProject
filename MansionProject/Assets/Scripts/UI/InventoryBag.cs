using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryBag : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;

    private bool isOpen = false;

    public UnityEvent OnHover;
    public UnityEvent OnHoverExit;

    public void UpdateSprite()
    { 
        if (isOpen)
        {
            targetImage.sprite = closedSprite; 
            isOpen = false;
        } 
        else
        {
            targetImage.sprite = openSprite; 
            isOpen = true;
        }
     
    }
    public void OnPointerEnter(PointerEventData evenData)
    { 
        if (!isOpen)
        OnHover.Invoke();
    }
    public void OnPointerExit(PointerEventData evenData)
    { 
        if (!isOpen)
        OnHoverExit.Invoke();
    }
}
