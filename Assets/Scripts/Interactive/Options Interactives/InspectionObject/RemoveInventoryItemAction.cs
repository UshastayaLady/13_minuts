using UnityEngine;

[CreateAssetMenu(fileName = "RemoveInventoryItemAction", menuName = "Game/Actions/Remove Inventory Item")]
public class RemoveInventoryItemAction : RealityAction
{
    [SerializeField] private ItemForInventory _item;

    public override bool Execute()
    {
        if (_item == null || InventoryManager.Instance == null)
        {
            Debug.LogError("Не назначен предмет или отсутствует менеджер инвентаря.", this);
            return false;
        }

        if (!InventoryManager.Instance.TakeFromIventory(_item))
        {
            Debug.LogWarning("Удаляемый предмет отсутствует в инвентаре.", this);
            return false;
        }

        return true;
    }
}