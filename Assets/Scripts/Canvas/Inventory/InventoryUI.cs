using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private ItemButton _itemButtonPrefab;
    [SerializeField] private Transform _buttonsParent;
    [SerializeField] private ItemDetailsView _detailsView;
    [SerializeField] private ItemForInventory _startViewItemsNull;

    private List<ItemButton> _buttons;
    private bool _started;

    private void Awake()
    {
        _buttons = new List<ItemButton>();
    }
    private void Start()
    {
        _started = true;
        UpdateInventory();
        if (_startViewItemsNull != null)
            _detailsView.Show(_startViewItemsNull);
    }

    private void OnEnable()
    {
        if (_started)
        {
            UpdateInventory();
            if(_startViewItemsNull != null)
                _detailsView.Show(_startViewItemsNull);
        }                
    }

    private void UpdateInventory()
    {
        foreach (var button in _buttons)
        {
            DisableButton(button);
        }

        foreach (var item in InventoryManager.Instance.GetInventory())
        {
            CreateButton(item);
        }
    }

    private void CreateButton(ItemForInventory item)
    {
        foreach (var button in _buttons)
        {
            if (button.gameObject.activeSelf == false)
            {
                button.Initialize(item);
                button.gameObject.SetActive(true);
                return;
            }
        }
        ItemButton itemButton = Instantiate(_itemButtonPrefab, _buttonsParent);
        itemButton.Initialize(item);
        _buttons.Add(itemButton);
        itemButton.Selected += OnItemSelected;
    }

    private void DisableButton(ItemButton button)
    {
        button.gameObject.SetActive(false);
    }

    private void OnItemSelected(ItemForInventory item)
    {
        _detailsView.Show(item);
    }
}
