using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
[DisallowMultipleComponent]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private LocalizationTable _table;
    [SerializeField] private string _key;

    private readonly LocalizationBinding _localization = new LocalizationBinding();
    private TMP_Text _text;

    public string Key => _key;
    public LocalizationTable Table => _table;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        _localization.Connect(Refresh);
    }

    private void OnDisable()
    {
        _localization.Disconnect();
    }

    public void SetKey(string key)
    {
        _key = key;
        Refresh();
    }

    public void SetSource(LocalizationTable table, string key)
    {
        _table = table;
        _key = key;
        Refresh();
    }

    public void Refresh()
    {
        if (_text == null)
            _text = GetComponent<TMP_Text>();

        _text.text = _localization.Service.GetText(_table, _key);
    }
}
