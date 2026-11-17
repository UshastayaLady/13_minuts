using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private ItemButton _itemButtonPrefab;
    [SerializeField] private Transform _buttonsParent;
    [SerializeField] private ItemDetailsView _detailsView;
    [SerializeField] private ItemForInventory _startViewItemsNull;

    private readonly List<ItemButton> _buttons =
        new List<ItemButton>();

    private readonly Dictionary<ItemButton, ItemForInventory> _items =
        new Dictionary<ItemButton, ItemForInventory>();

    private bool _started;

    private void Start()
    {
        _started = true;
        UpdateInventory();
    }

    private void OnEnable()
    {
        if (_started)
            UpdateInventory();
    }

    private void UpdateInventory()
    {
        foreach (ItemButton button in _buttons)
        {
            button.SetSelected(false);
            button.gameObject.SetActive(false);
        }

        _items.Clear();

        ItemButton firstButton = null;

        foreach (ItemForInventory item
                 in InventoryManager.Instance.GetInventory())
        {
            if (item == null)
                continue;

            ItemButton button = CreateButton(item);

            if (firstButton == null)
                firstButton = button;
        }

        if (firstButton != null)
            SelectButton(firstButton);
        else
            _detailsView.Show(_startViewItemsNull);
    }

    private ItemButton CreateButton(ItemForInventory item)
    {
        foreach (ItemButton button in _buttons)
        {
            if (!button.gameObject.activeSelf)
            {
                button.Initialize(item);
                _items[button] = item;
                button.gameObject.SetActive(true);

                return button;
            }
        }

        ItemButton newButton = Instantiate(
            _itemButtonPrefab,
            _buttonsParent);

        newButton.Initialize(item);

        _buttons.Add(newButton);
        _items[newButton] = item;

        // Запоминаем именно кнопку: даже если одинаковых
        // предметов несколько, галочка будет только у одной.
        newButton.Selected += _ => SelectButton(newButton);

        newButton.gameObject.SetActive(true);

        return newButton;
    }

    private void SelectButton(ItemButton selectedButton)
    {
        if (!_items.TryGetValue(
                selectedButton, out ItemForInventory item))
        {
            return;
        }

        foreach (ItemButton button in _buttons)
            button.SetSelected(button == selectedButton);

        _detailsView.Show(item);
    }
}