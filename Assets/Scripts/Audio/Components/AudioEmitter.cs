using UnityEngine;

namespace GameAudio
{
    public sealed class AudioEmitter : MonoBehaviour
    {
        [SerializeField] private SoundDefinition _sound;
        [SerializeField] private bool _playOnEnable;
        private SoundHandle _handle;
        private void OnEnable() { if (_playOnEnable) Play(); }
        public void Play()
        {
            Stop();
            if (AudioManager.Instance != null) _handle = AudioManager.Instance.Play(_sound, transform.position, transform);
        }
        public void Stop() => _handle.Stop();
        private void OnDisable() => Stop();
    }
}
