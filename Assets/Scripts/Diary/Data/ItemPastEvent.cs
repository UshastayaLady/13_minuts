using UnityEngine;

[CreateAssetMenu(fileName = "ItemPastEvent", menuName = "Game/ItemPastEvent")]
public class ItemPastEvent : ScriptableObject
{
    [SerializeField] private string _itemPastEvent;

    public string Description => _itemPastEvent;
}