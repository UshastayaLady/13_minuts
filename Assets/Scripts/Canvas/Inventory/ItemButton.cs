using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ItemButton : MonoBehaviour
{
    private readonly LocalizationBinding _localization = new LocalizationBinding();

    [SerializeField] private Image _checkMark;
    [SerializeField] private TMP_Text _textForName;

    private Button _button;
    private ItemForInventory _itemForInventory;

    public event Action<ItemForInventory> Selected;

    private void Awake()
    {
        _button = GetComponent<Button>();
        SetSelected(false);
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClick);
        _localization.Connect(RefreshText);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClick);
        _localization.Disconnect();
        SetSelected(false);
    }

    public void Initialize(ItemForInventory itemForInventory)
    {
        _itemForInventory = itemForInventory;
        SetSelected(false);
        RefreshText();
    }

    public void SetSelected(bool selected)
    {
        if (_checkMark != null)
            _checkMark.gameObject.SetActive(selected);
    }

    private void RefreshText()
    {
        _textForName.text = _itemForInventory != null ? _localization.Service.GetText(_itemForInventory.Localization, _itemForInventory.NameKey) : string.Empty;
    }

    private void OnButtonClick()
    {
        if (_itemForInventory != null)
            Selected?.Invoke(_itemForInventory);
    }
}
