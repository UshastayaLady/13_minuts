using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class MouseSensitivitySlider : MonoBehaviour
{
    // Значение слайдера 1 соответствует чувствительности 0.1
    private const float BaseSensitivity = 0.1f;

    [Tooltip("Необязательный текст для отображения значения")]
    [SerializeField] private TMP_Text _valueText;

    private Slider _slider;
    private bool _hasChanges;

    private void Awake()
    {
        _slider = GetComponent<Slider>();

        _slider.minValue = 0.1f;
        _slider.maxValue = 5f;
        _slider.wholeNumbers = false;
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(OnValueChanged);

        Refresh();
    }

    private void Start()
    {
        // Повторная синхронизация после Awake всех объектов сцены
        Refresh();
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnValueChanged);

        SaveChanges();
    }

    private void Refresh()
    {
        MouseManager manager = MouseManager.Instance;

        float sensitivity = manager != null ? manager.MouseSensitivity : PlayerPrefs.GetFloat("Settings.MouseSensitivity", BaseSensitivity);

        sensitivity = Mathf.Clamp(sensitivity, 0.01f, 0.5f);

        _slider.interactable = true;
        _slider.SetValueWithoutNotify(sensitivity / BaseSensitivity);

        UpdateValueText(_slider.value);
    }

    private void OnValueChanged(float value)
    {
        float sensitivity = Mathf.Clamp(value * BaseSensitivity, 0.01f, 0.5f);

        MouseManager manager = MouseManager.Instance;

        if (manager != null)
        {
            manager.SetMouseSensitivity(sensitivity);
        }
        else
        {
            PlayerPrefs.SetFloat("Settings.MouseSensitivity", sensitivity);
        }

        _hasChanges = true;
        UpdateValueText(value);
    }

    private void UpdateValueText(float value)
    {
        if (_valueText != null)
            _valueText.text = $"{value:0.0}×";
    }

    private void SaveChanges()
    {
        if (!_hasChanges)
            return;

        PlayerPrefs.Save();
        _hasChanges = false;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveChanges();
    }

    private void OnApplicationQuit()
    {
        SaveChanges();
    }
}