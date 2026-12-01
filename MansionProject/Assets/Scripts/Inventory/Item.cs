using Inventory;
using NUnit.Framework.Interfaces;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Item : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    [SerializeField] private Image image;

    public ItemBase ItemData { get; private set; }
    public ItemSlots OriginSlot { get; private set; }

    private Transform initalTransform;

    public void Initialize(ItemBase itemInfo, ItemSlots slot)
    {
        ItemData = itemInfo;
        image.sprite = itemInfo.itemIcon;
        OriginSlot = slot;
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

    public void OnDrop(PointerEventData eventData)
    {
        if (transform.parent != null)
        {
            transform.parent.GetComponentInParent<IDropHandler>()?.OnDrop(eventData); //gör så vi kan droppa items på slots igenom andra item images
        }
    }
}

  
