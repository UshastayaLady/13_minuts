using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private List<ItemForInventory> _listObjectInInventory = new List<ItemForInventory>();
   
    public static InventoryManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void PutInIventory(ItemForInventory itemForInventory)
    {
        if (itemForInventory == null) return;

        _listObjectInInventory.Add(itemForInventory);
        GameAudio.GameAudioEvents.NotifyItemReceived();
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

    public List<ItemForInventory> GetInventory()
    {
        return _listObjectInInventory;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
