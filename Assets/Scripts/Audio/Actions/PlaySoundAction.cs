using UnityEngine;

namespace GameAudio
{
    [CreateAssetMenu(menuName = "Game/Actions/Play Sound", fileName = "PlaySoundAction")]
    public sealed class PlaySoundAction : RealityAction
    {
        [SerializeField] private SoundDefinition _sound;
        public override bool Execute()
        {
            if (_sound == null || AudioManager.Instance == null) return false;
            return AudioManager.Instance.Play(_sound, forceOneShot: true).IsPlaying;
        }
    }
}
