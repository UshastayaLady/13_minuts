using UnityEngine;

namespace GameAudio
{
    [CreateAssetMenu(menuName = "Game/Audio/Configuration", fileName = "AudioConfiguration")]
    public sealed class AudioConfiguration : ScriptableObject
    {
        public MusicPlaylist Music;
        public SoundDefinition ButtonClick;
        public SoundDefinition ItemReceived;
        public SoundDefinition Death;
        public SoundDefinition TimerWarning;
        public SoundDefinition TimeExpired;
        public SoundDefinition Respawn;
        [Min(1)] public int PoolSize = 24;
        public bool AutomaticallyAttachButtonSounds = true;
    }
}
