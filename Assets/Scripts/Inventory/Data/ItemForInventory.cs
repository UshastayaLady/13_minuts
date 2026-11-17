using UnityEngine;

[CreateAssetMenu(fileName = "ItemForInventory", menuName = "Game/ItemForInventory")]
public class ItemForInventory : ScriptableObject
{
    public Sprite Icon;

    [Header("Локализация")]
    public LocalizationTable Localization;
    public string NameKey;
    public string DescriptionKey;
}
