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

        _slider.interactable = manager != null;

        if (manager == null)
            return;

        float sliderValue =
            manager.MouseSensitivity / BaseSensitivity;

        _slider.SetValueWithoutNotify(sliderValue);

        UpdateValueText(_slider.value);
    }

    private void OnValueChanged(float value)
    {
        MouseManager manager = MouseManager.Instance;

        if (manager == null)
            return;

        manager.SetMouseSensitivity(value * BaseSensitivity);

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