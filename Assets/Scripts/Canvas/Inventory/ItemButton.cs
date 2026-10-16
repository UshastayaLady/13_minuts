using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private Image _checkMark;
    [SerializeField] private TMP_Text _textForName;

    private Button _button;
    private ItemForInventory _itemForInventory;     

    public event Action<ItemForInventory> Selected;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _checkMark.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClick);
    }
    private void OnButtonClick()
    {
        Selected?.Invoke(_itemForInventory);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClick);
    }
    public void Initialize(ItemForInventory itemForInventory)
    {
        _itemForInventory = itemForInventory;
        _textForName.text = itemForInventory.NameObject;
    }
}
