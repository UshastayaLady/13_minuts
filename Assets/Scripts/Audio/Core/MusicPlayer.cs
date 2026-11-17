using UnityEngine;

namespace GameAudio
{
    public sealed class MusicPlayer : MonoBehaviour
    {
        private AudioManager _manager;
        private AudioSource _source;
        private MusicPlaylist _playlist;
        private int _index;
        private bool _playing;
        private bool _paused;
        private float _fade;
        internal void Initialize(AudioManager manager)
        {
            _manager = manager;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }
        public void Play(MusicPlaylist playlist)
        {
            if (_playlist == playlist && _playing) return;
            Stop();
            _playlist = playlist;
            _index = -1;
            Next();
        }
        public void Stop()
        {
            _playing = false;
            if (_source != null) { _source.Stop(); _source.clip = null; }
        }
        private void Next()
        {
            if (_playlist == null || _playlist.Tracks == null || _playlist.Tracks.Length == 0) { Stop(); return; }
            for (int checkedCount = 0; checkedCount < _playlist.Tracks.Length; checkedCount++)
            {
                _index++;
                if (_index >= _playlist.Tracks.Length)
                {
                    if (!_playlist.Repeat) { Stop(); return; }
                    _index = 0;
                }
                if (_playlist.Tracks[_index] == null) continue;
                _source.clip = _playlist.Tracks[_index];
                _source.outputAudioMixerGroup = _playlist.Output;
                _fade = _playlist.FadeSeconds > 0f ? 0f : 1f;
                RefreshVolume();
                _source.Play();
                if (_paused) _source.Pause();
                _playing = true;
                return;
            }
            Stop();
        }
        private void Update()
        {
            if (!_playing || _paused) return;
            if (!_source.isPlaying) { Next(); return; }
            float duration = _playlist.FadeSeconds;
            _fade = duration <= 0f ? 1f : Mathf.Clamp01(Mathf.Min(_source.time, _source.clip.length - _source.time) / duration);
            RefreshVolume();
        }
        public void RefreshVolume()
        {
            if (_source != null && _playlist != null)
                _source.volume = _playlist.Volume * _manager.GetGain(AudioBus.Music) * _fade;
        }
        public void SetPaused(bool paused)
        {
            if (_paused == paused) return;
            _paused = paused;
            if (!_playing) return;
            if (paused) _source.Pause(); else _source.UnPause();
        }
    }
}
