using UnityEngine;
using UnityEngine.UI;

namespace GameAudio
{
    [DisallowMultipleComponent, RequireComponent(typeof(Button))]
    public sealed class UIButtonSound : MonoBehaviour
    {
        [SerializeField] private SoundDefinition _overrideSound;
        [SerializeField] private bool _mute;
        private Button _button;
        private void Awake() => _button = GetComponent<Button>();
        private void OnEnable() => _button.onClick.AddListener(Play);
        private void OnDisable() => _button.onClick.RemoveListener(Play);
        public void Play()
        {
            var manager = AudioManager.Instance;
            if (_mute || manager == null) return;
            manager.Play(_overrideSound != null ? _overrideSound : manager.Configuration.ButtonClick,
                surviveSceneChange: true, forceOneShot: true);
        }
    }
}
