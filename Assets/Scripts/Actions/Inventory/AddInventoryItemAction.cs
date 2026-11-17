using UnityEngine;

[CreateAssetMenu(fileName = "AddInventoryItemAction", menuName = "Game/Actions/Add Inventory Item")]
public class AddInventoryItemAction : RealityAction
{
    [SerializeField] private ItemForInventory _item;

    public override bool Execute()
    {
        if (_item == null || InventoryManager.Instance == null)
        {
            Debug.LogError("Не назначен предмет или отсутствует менеджер инвентаря.", this);
            return false;
        }

        InventoryManager.Instance.PutInIventory(_item);
        return true;
    }
}