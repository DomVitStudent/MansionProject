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
        public ItemBase heldItem;
        [SerializeField] GameObject itemPrefab;
        public bool isSelected;
        
        private InventoryManager inventoryManager;
        
        public void Start()
        {
            inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>(); 
        }
        
        public void AddItem(ItemBase item)
        {
            GameObject newItem = Instantiate(itemPrefab, this.transform);
            newItem.GetComponent<Item>().SetItem(item, item.itemIcon);

            heldItem = item;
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
            if (heldItem)
            {
                inventoryManager.DeselectAllSlots();
                isSelected = true;

                inventoryManager.ShowItem(heldItem);
            }
          
        }
        
    }
}
