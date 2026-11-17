using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameAudio
{
    public readonly struct SoundHandle
    {
        private readonly AudioManager _owner;
        private readonly ulong _id;
        internal SoundHandle(AudioManager owner, ulong id) { _owner = owner; _id = id; }
        public bool IsPlaying => _owner != null && _owner.IsPlaying(_id);
        public void Stop() { if (_owner != null) _owner.Stop(_id); }
    }

    public sealed class AudioManager : MonoBehaviour
    {
        private sealed class Voice
        {
            public AudioSource Source;
            public SoundDefinition Sound;
            public Transform Follow;
            public bool HasFollow;
            public bool Persistent;
            public bool Paused;
            public Scene Scene;
            public ulong Id;
        }

        public static AudioManager Instance { get; private set; }
        public AudioConfiguration Configuration { get; private set; }
        public MusicPlayer Music { get; private set; }
        private readonly List<Voice> _voices = new List<Voice>();
        private readonly Dictionary<SoundDefinition, float> _lastPlayed = new Dictionary<SoundDefinition, float>();
        private readonly float[] _volumes = new float[6];
        private ulong _nextId;
        private bool _paused;
        private bool _dirty;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var configuration = Resources.Load<AudioConfiguration>("AudioConfiguration");
            if (configuration == null) return;
            var root = new GameObject("Audio System");
            var manager = root.AddComponent<AudioManager>();
            manager.Initialize(configuration);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            for (int i = 0; i < _volumes.Length; i++)
                _volumes[i] = Mathf.Clamp01(PlayerPrefs.GetFloat("Settings.Audio." + (AudioBus)i, 1f));
            SceneManager.sceneUnloaded += SceneUnloaded;
        }

        private void Initialize(AudioConfiguration configuration)
        {
            Configuration = configuration;
            for (int i = 0; i < Mathf.Max(1, configuration.PoolSize); i++)
            {
                var child = new GameObject("Voice " + i);
                child.transform.SetParent(transform);
                var source = child.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _voices.Add(new Voice { Source = source });
            }
            Music = gameObject.AddComponent<MusicPlayer>();
            Music.Initialize(this);
            gameObject.AddComponent<GameAudioController>().Initialize(this);
            Music.Play(configuration.Music);
        }

        public SoundHandle Play(SoundDefinition sound, Vector3 position = default,
            Transform follow = null, bool surviveSceneChange = false, bool forceOneShot = false, bool critical = false)
        {
            if (sound == null) return default;
            var clip = sound.PickClip();
            if (clip == null) return default;
            float now = Time.unscaledTime;
            if (!critical && _lastPlayed.TryGetValue(sound, out float last) && now - last < sound.Cooldown) return default;
            Voice free = null;
            int count = 0;
            foreach (var voice in _voices)
            {
                if (voice.Sound != null && !voice.Paused && !voice.Source.isPlaying) Release(voice);
                if (voice.Sound == sound) count++;
                if (voice.Sound == null && free == null) free = voice;
            }
            if (!critical && count >= Mathf.Max(1, sound.MaxInstances)) return default;
            if (free == null && critical && _voices.Count > 0)
            {
                free = _voices[0];
                foreach (var voice in _voices)
                    if (voice.Id < free.Id) free = voice;
                Release(free);
            }
            if (free == null) return default;
            free.Sound = sound;
            free.Follow = follow;
            free.HasFollow = follow != null;
            free.Persistent = surviveSceneChange || sound.SurviveSceneChange;
            free.Scene = follow != null ? follow.gameObject.scene : SceneManager.GetActiveScene();
            free.Id = ++_nextId;
            var source = free.Source;
            source.transform.position = follow != null ? follow.position : position;
            source.clip = clip;
            source.outputAudioMixerGroup = sound.Output;
            source.volume = sound.Volume * GetGain(sound.Bus);
            source.pitch = Random.Range(Mathf.Clamp(Mathf.Min(sound.PitchRange.x, sound.PitchRange.y), 0.1f, 3f),
                Mathf.Clamp(Mathf.Max(sound.PitchRange.x, sound.PitchRange.y), 0.1f, 3f));
            source.spatialBlend = sound.SpatialBlend;
            source.minDistance = Mathf.Max(0.01f, sound.MinDistance);
            source.maxDistance = Mathf.Max(source.minDistance, sound.MaxDistance);
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            source.loop = sound.Loop && !forceOneShot;
            source.ignoreListenerPause = sound.IgnorePause;
            source.Play();
            free.Paused = _paused && !sound.IgnorePause;
            if (free.Paused) source.Pause();
            _lastPlayed[sound] = now;
            return new SoundHandle(this, free.Id);
        }

        private void Update()
        {
            foreach (var voice in _voices)
            {
                if (voice.Sound == null) continue;
                if (voice.HasFollow && voice.Follow == null)
                {
                    if (!voice.Persistent) { Release(voice); continue; }
                    voice.HasFollow = false;
                }
                if (voice.Follow != null) voice.Source.transform.position = voice.Follow.position;
                if (!voice.Paused && !voice.Source.isPlaying) Release(voice);
            }
        }

        internal bool IsPlaying(ulong id)
        {
            foreach (var voice in _voices)
                if (voice.Id == id && voice.Sound != null) return voice.Paused || voice.Source.isPlaying;
            return false;
        }

        internal void Stop(ulong id)
        {
            foreach (var voice in _voices)
                if (voice.Id == id && voice.Sound != null) { Release(voice); return; }
        }

        private static void Release(Voice voice)
        {
            voice.Source.Stop();
            voice.Source.clip = null;
            voice.Sound = null;
            voice.Follow = null;
            voice.HasFollow = false;
            voice.Paused = false;
            voice.Id = 0;
        }

        private void SceneUnloaded(Scene scene)
        {
            foreach (var voice in _voices)
                if (voice.Sound != null && !voice.Persistent && voice.Scene == scene) Release(voice);
            _lastPlayed.Clear();
        }

        public float GetVolume(AudioBus bus) => _volumes[(int)bus];
        public float GetGain(AudioBus bus) => GetVolume(AudioBus.Master) * (bus == AudioBus.Master ? 1f : GetVolume(bus));

        public void SetVolume(AudioBus bus, float value)
        {
            _volumes[(int)bus] = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat("Settings.Audio." + bus, _volumes[(int)bus]);
            _dirty = true;
            foreach (var voice in _voices)
                if (voice.Sound != null) voice.Source.volume = voice.Sound.Volume * GetGain(voice.Sound.Bus);
            if (Music != null) Music.RefreshVolume();
        }

        public void SetPaused(bool paused)
        {
            _paused = paused;
            foreach (var voice in _voices)
            {
                if (voice.Sound == null || voice.Sound.IgnorePause || voice.Paused == paused) continue;
                voice.Paused = paused;
                if (paused) voice.Source.Pause(); else voice.Source.UnPause();
            }
            if (Music != null) Music.SetPaused(paused);
        }

        public void SaveSettings() { if (_dirty) { PlayerPrefs.Save(); _dirty = false; } }
        private void OnApplicationPause(bool paused) { if (paused) SaveSettings(); }
        private void OnApplicationQuit() => SaveSettings();
        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneUnloaded -= SceneUnloaded;
            SaveSettings();
            Instance = null;
        }
    }
}
