using UnityEngine;

[CreateAssetMenu(fileName = "ItemPastEvent", menuName = "Game/ItemPastEvent")]
public class ItemPastEvent : ScriptableObject
{
    [SerializeField] private string _itemPastEvent;
    [SerializeField] private string _itemPastEventEnglish;

    public string Description => LocalizationManager.Service.CurrentLanguage == GameLanguage.English
        && !string.IsNullOrWhiteSpace(_itemPastEventEnglish)
            ? _itemPastEventEnglish
            : _itemPastEvent;
}
