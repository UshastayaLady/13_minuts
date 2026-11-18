using UnityEngine;
using UnityEngine.UI;

namespace GameAudio
{
    [RequireComponent(typeof(Slider))]
    public sealed class AudioVolumeSlider : MonoBehaviour
    {
        [SerializeField] private AudioBus _bus = AudioBus.Master;
        private Slider _slider;
        private void Awake()
        {
            _slider = GetComponent<Slider>();
            _slider.minValue = 0f;
            _slider.maxValue = 1f;
            _slider.wholeNumbers = false;
        }
        private void OnEnable()
        {
            Refresh();
            _slider.onValueChanged.AddListener(ChangeVolume);
        }
        private void Start() => Refresh();
        public void Refresh()
        {
            if (AudioManager.Instance != null) _slider.SetValueWithoutNotify(AudioManager.Instance.GetVolume(_bus));
        }
        private void ChangeVolume(float value)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetVolume(_bus, value);
        }
        private void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(ChangeVolume);
            if (AudioManager.Instance != null) AudioManager.Instance.SaveSettings();
        }
    }
}
