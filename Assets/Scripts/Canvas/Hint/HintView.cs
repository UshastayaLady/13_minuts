using UnityEngine;
using UnityEngine.UI;

public class HintView : MonoBehaviour
{
    [SerializeField] private Image _image;

    private void Awake()
    {
        Hide();
    }

    public void Show(Sprite icon)
    {
        _image.sprite = icon;
        _image.enabled = icon != null;
    }

    public void Hide()
    {
        _image.enabled = false;
    }
}