using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Inventory
{
    public class ItemSlots : MonoBehaviour, IPointerClickHandler, IDropHandler,  IPointerEnterHandler, IPointerExitHandler
    {
        //Data
        public ItemBase HeldItem { get; private set; }
        [SerializeField] GameObject itemPrefab;
        public bool isSelected;

        private GameObject currentItem = null;
        
        private InventoryManager inventoryManager; 

        Image image;
        
        public void Start()
        {
            inventoryManager = GameObject.Find("InventoryCanvas").GetComponent<InventoryManager>();  
            image = GetComponent<Image>();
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
            image.color = Color.white;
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
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null)
            {
                return;
            }

            if (HeldItem && eventData.pointerDrag.TryGetComponent(out Item draggedItem))
            {

                if (draggedItem.OriginSlot == this) return;

                if (HeldItem.TryCombine(draggedItem.ItemData, out ItemBase output) ||
                    draggedItem.ItemData.TryCombine(HeldItem, out output))
                {
                    image.color = Color.green;
                } 
                else
                {
                    image.color = Color.red;
                }
            } 
            else
            {
                image.color = Color.red;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData.pointerDrag != null)
            {
                image.color = Color.white;
            }
        }

    }
}
