using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GameAudio
{
    public sealed class GameAudioController : MonoBehaviour
    {
        private AudioManager _manager;
        private SoundHandle _warning;
        private SoundHandle _transition;
        private bool _awaitingRespawn;
        private Coroutine _respawn;
        private float _nextButtonScan;
        internal void Initialize(AudioManager manager) => _manager = manager;
        private void OnEnable()
        {
            GameAudioEvents.ItemReceived += OnItemReceived;
            GameAudioEvents.TimerWarning += OnTimerWarning;
            GameAudioEvents.LoopEnded += OnLoopEnded;
            GameAudioEvents.PlayerReady += OnPlayerReady;
        }
        private void OnDisable()
        {
            GameAudioEvents.ItemReceived -= OnItemReceived;
            GameAudioEvents.TimerWarning -= OnTimerWarning;
            GameAudioEvents.LoopEnded -= OnLoopEnded;
            GameAudioEvents.PlayerReady -= OnPlayerReady;
        }
        private void OnItemReceived() => _manager.Play(_manager.Configuration.ItemReceived, forceOneShot: true);
        private void OnTimerWarning() => _warning = _manager.Play(_manager.Configuration.TimerWarning, forceOneShot: true);
        private void OnLoopEnded(LoopEndReason reason)
        {
            if (_respawn != null) { StopCoroutine(_respawn); _respawn = null; }
            _warning.Stop();
            _transition.Stop();
            _manager.SetPaused(false);
            var sound = reason == LoopEndReason.Death ? _manager.Configuration.Death : _manager.Configuration.TimeExpired;
            _transition = _manager.Play(sound, surviveSceneChange: true, forceOneShot: true, critical: true);
            _awaitingRespawn = true;
        }
        private void OnPlayerReady()
        {
            if (!_awaitingRespawn) return;
            _awaitingRespawn = false;
            _respawn = StartCoroutine(PlayRespawn());
        }
        private IEnumerator PlayRespawn()
        {
            yield return null;
            while (_transition.IsPlaying) yield return null;
            _transition = _manager.Play(_manager.Configuration.Respawn, forceOneShot: true, critical: true);
            _respawn = null;
        }
        private void Update()
        {
            if (_manager == null || !_manager.Configuration.AutomaticallyAttachButtonSounds || Time.unscaledTime < _nextButtonScan) return;
            _nextButtonScan = Time.unscaledTime + 0.25f;
            foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include))
                if (button.GetComponent<UIButtonSound>() == null) button.gameObject.AddComponent<UIButtonSound>();
        }
    }
}
