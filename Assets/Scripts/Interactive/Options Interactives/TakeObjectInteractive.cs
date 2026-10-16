using UnityEngine;

public class TakeObjectInteractive : Interactive
{
    [SerializeField] private ItemForInventory _item;

    protected override void StartInteractive()
    {
        InventoryManager.Instance.PutInIventory(_item);
        this.gameObject.SetActive(false);

        Debug.Log("Я подбираю объект");
    }
}
