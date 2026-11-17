using UnityEngine;
using UnityEngine.Audio;

namespace GameAudio
{
    [CreateAssetMenu(menuName = "Game/Audio/Music Playlist", fileName = "MusicPlaylist")]
    public sealed class MusicPlaylist : ScriptableObject
    {
        public AudioClip[] Tracks = new AudioClip[0];
        public bool Repeat = true;
        [Range(0f, 1f)] public float Volume = 0.6f;
        [Min(0f)] public float FadeSeconds = 1f;
        public AudioMixerGroup Output;
    }
}
