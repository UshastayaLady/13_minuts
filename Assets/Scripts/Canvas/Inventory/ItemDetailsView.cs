using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailsView : MonoBehaviour
{
    private readonly LocalizationBinding _localization = new LocalizationBinding();

    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _description;

    private ItemForInventory _currentItem;

    private void OnEnable()
    {
        _localization.Connect(RefreshText);
    }

    private void OnDisable()
    {
        _localization.Disconnect();
    }

    public void Show(ItemForInventory item)
    {
        _currentItem = item;

        _image.sprite = item != null ? item.Icon : null;
        _image.enabled = _image.sprite != null;

        RefreshText();
    }

    private void RefreshText()
    {
        _description.text = _currentItem != null ? _localization.Service.GetText(_currentItem.Localization, _currentItem.DescriptionKey) : string.Empty;
    }
}
