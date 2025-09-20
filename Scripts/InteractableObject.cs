using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Item Settings")]
    public string ItemName;
    public bool CanBePickedUp = true; 

    public string GetItemName()
    {
        return ItemName;
    }

    public void Interact()
    {
        if (CanBePickedUp)
        {
            if(!InventorySystem.Instance.CheckIfFull())
            {
            InventorySystem.Instance.AddToInventory(ItemName);
            Destroy(gameObject); 
            }
        }
        else
        {
            Debug.Log("inventory is full");
        }
    }
}
