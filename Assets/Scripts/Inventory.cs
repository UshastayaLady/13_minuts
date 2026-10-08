using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    private List<ItemForInventory> _listObjectInInventory;

    private void Awake()
    {
        _listObjectInInventory = new List<ItemForInventory>();
    }

    public void PutInIventory(ItemForInventory itemForInventory)
    {
        if (itemForInventory == null) return;

        _listObjectInInventory.Add(itemForInventory);
    }
    public bool TakeFromIventory(ItemForInventory itemForInventory)
    {
        return _listObjectInInventory.Remove(itemForInventory);
    }

    public bool FindFromIventory(ItemForInventory itemForInventory)
    {
        return _listObjectInInventory.Contains(itemForInventory);
    }

    public void Clear()
    {
        _listObjectInInventory.Clear();
    }
}
