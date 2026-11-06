using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
[DisallowMultipleComponent]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private LocalizationTable _table;
    [SerializeField] private string _key;

    private TMP_Text _text;

    public string Key => _key;
    public LocalizationTable Table => _table;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        LocalizationManager.LanguageChanged += Refresh;
        Refresh();
    }

    public void SetKey(string key)
    {
        _key = key;
        Refresh();
    }

    // Назначает таблицу и ключ одновременно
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

        if (string.IsNullOrWhiteSpace(_key))
        {
            _text.text = string.Empty;
            return;
        }

        if (_table == null)
        {
            _text.text = $"[{_key}]";
            return;
        }

        LocalizationManager manager = LocalizationManager.Instance;

        GameLanguage language = manager != null
            ? manager.CurrentLanguage
            : GameLanguage.Russian;

        _text.text = _table.GetText(_key, language);
    }

    private void OnDisable()
    {
        LocalizationManager.LanguageChanged -= Refresh;
    }
}