using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ItemDropOff : MonoBehaviour, IDropHandler
{
    [Header("Settings")]
    [SerializeField] private ItemBase correctItem;
    [SerializeField] private ItemBase outcomeItem;

    public UnityEvent OnCorrectItem;

    public UnityEvent OnWrongItem;

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("dropped");
        GameObject droppedGameobject = eventData.pointerDrag; 
        if (droppedGameobject != null)
        {
            ItemBase gameobjectItem = droppedGameobject.GetComponent<ItemBase>();  
            if (gameobjectItem == correctItem)
            {
                OnCorrectItem.Invoke();
                Destroy(droppedGameobject); //kanske skapa nån funktion till inventory slots som tar bort items
            } 
            else
            {
                OnWrongItem.Invoke();
            }
        } 
    
    }
}
