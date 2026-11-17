using UnityEngine;
using UnityEngine.Audio;

namespace GameAudio
{
    public enum AudioBus { Master, Music, Effects, UI, Ambience, Voice }

    [CreateAssetMenu(menuName = "Game/Audio/Sound", fileName = "Sound")]
    public sealed class SoundDefinition : ScriptableObject
    {
        public AudioClip[] Clips = new AudioClip[0];
        public AudioBus Bus = AudioBus.Effects;
        public AudioMixerGroup Output;
        [Range(0f, 1f)] public float Volume = 1f;
        public Vector2 PitchRange = Vector2.one;
        [Range(0f, 1f)] public float SpatialBlend;
        [Min(0.01f)] public float MinDistance = 1f;
        [Min(0.01f)] public float MaxDistance = 25f;
        [Min(0f)] public float Cooldown;
        [Min(1)] public int MaxInstances = 4;
        public bool Loop;
        public bool SurviveSceneChange;
        public bool IgnorePause;

        public AudioClip PickClip()
        {
            if (Clips == null || Clips.Length == 0) return null;
            int start = Random.Range(0, Clips.Length);
            for (int i = 0; i < Clips.Length; i++)
            {
                var clip = Clips[(start + i) % Clips.Length];
                if (clip != null) return clip;
            }
            return null;
        }
    }
}
