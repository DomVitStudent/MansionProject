using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Inventory
{
    public class ItemSlots : MonoBehaviour, IPointerClickHandler, IDropHandler
    {
        //Data
        public ItemBase HeldItem { get; private set; }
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
            currentItem.GetComponent<Item>().Initialize(item, this);


            HeldItem = item;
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
            if (HeldItem)
            {
                inventoryManager.DeselectAllSlots();
                isSelected = true;

                inventoryManager.ShowItem(HeldItem);
            }
          
        } 
        public void ClearSlot()
        {
            HeldItem = null;

            Destroy(currentItem);
        }
        public void OnDrop(PointerEventData eventData)
        {
            if (HeldItem == null || eventData.pointerDrag == null)
            {
                return;
            }
        

            if (eventData.pointerDrag.TryGetComponent(out Item draggedItem))
            {
                if (draggedItem.OriginSlot == this) return;

                if (HeldItem.TryCombine(draggedItem.ItemData, out ItemBase output) ||
                    draggedItem.ItemData.TryCombine(HeldItem, out output))
                {
                    draggedItem.OriginSlot.ClearSlot();
                    AddItem(output);
                }
            }
        }

    }
}
