using Inventory;
using UnityEngine;
using UnityEngine.Events;

public class ItemCheck : MonoBehaviour
{
    public UnityEvent OnCorrectItem;
    public void CheckItem(ItemBase item)
    {
        if (InventoryManager.ownedItems.Contains(item))
        {
            OnCorrectItem.Invoke();
        }

    }
}
