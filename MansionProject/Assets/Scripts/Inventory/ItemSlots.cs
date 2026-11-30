using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Inventory
{
    public class ItemSlots : MonoBehaviour, IPointerClickHandler
    {
        //Data
        public ItemBase heldItemData;
        [SerializeField] GameObject itemPrefab;
        public bool isSelected;

        private GameObject currentItem = null;
        
        private InventoryManager inventoryManager;
        
        public void Start()
        {
            inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>(); 
        }
        
        public void AddItem(ItemBase item)
        {
            if (currentItem != null)
            {
                Destroy(currentItem);
            }
            currentItem = Instantiate(itemPrefab, this.transform);
            currentItem.GetComponent<Item>().SetItem(item, item.itemIcon);


            heldItemData = item;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                OnLeftClick();
            }
        }

        public void OnLeftClick()
        { 
            if (heldItemData)
            {
                inventoryManager.DeselectAllSlots();
                isSelected = true;

                inventoryManager.ShowItem(heldItemData);
            }
          
        } 
        public void ClearSlot()
        {
            heldItemData = null;

            Destroy(currentItem);
        }
        
    }
}
