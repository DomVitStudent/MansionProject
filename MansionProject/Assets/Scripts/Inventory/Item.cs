using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Item : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Image image;

    public ItemBase itemData { get; private set; }

    private Transform initalTransform;

    public void SetItem(ItemBase itemInfo, Sprite itemImage)
    {
        itemData = itemInfo;
        image.sprite = itemImage;
    }
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("OnDrag");
        transform.position = Input.mousePosition;
    }
    
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("OnBeginDrag");
        initalTransform = transform.parent; 
        transform.SetParent(transform.root);
        transform.SetAsLastSibling(); 

        image.raycastTarget = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("OnEndDrag"); 
        transform.SetParent(initalTransform);


        image.raycastTarget = true;
    }
    
}
