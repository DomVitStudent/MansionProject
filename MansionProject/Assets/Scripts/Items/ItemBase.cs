using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Item", menuName = "AddItemData/ItemBase")]
public class ItemBase : ScriptableObject
{
    [SerializeField]
    public string itemName;
    
    [TextArea]
    [SerializeField]
    public string itemDescription;
    
    [SerializeField]
    public Sprite itemIcon;

    [SerializeField]
    public ItemBase combinationItem;

    [SerializeField]
    public ItemBase ItemOutput;

    [SerializeField]
    public string outputMessage; //gör så detta meddelande kommer up vid kombination

    public bool TryCombine(ItemBase otherItem, out ItemBase result)
    {
        if (otherItem == combinationItem && otherItem != null)
        {
            result = ItemOutput;
            return true;
        }
        result = null; 
        return false;
    }
}
