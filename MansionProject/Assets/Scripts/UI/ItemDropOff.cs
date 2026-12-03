using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ItemDropOff : MonoBehaviour, IDropHandler
{
    [Header("Settings")]
    [SerializeField] private ItemBase correctItem;

    public UnityEvent OnCorrectItem;

    public UnityEvent OnWrongItem;

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("dropped");
        GameObject droppedGameobject = eventData.pointerDrag; 
        if (droppedGameobject != null)
        {
            Item droppedItem = droppedGameobject.GetComponent<Item>();  
            if (droppedItem != null && droppedItem.ItemData == correctItem)
            {
                OnCorrectItem.Invoke(); 
                
            } 
            else
            {
                OnWrongItem.Invoke();
            }
        } 
    
    }
}
