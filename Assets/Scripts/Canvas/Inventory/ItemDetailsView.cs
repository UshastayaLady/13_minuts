using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailsView : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _description;

    public void Show(ItemForInventory item)
    {
        _image.sprite = item.Icon;
        _description.text = item.Description;
    }    
}
