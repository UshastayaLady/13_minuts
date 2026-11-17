using System;
using UnityEngine;

namespace GameAudio
{
    public enum LoopEndReason { Death, TimeExpired }

    // Gameplay publishes facts; all sound selection stays in the audio folder.
    public static class GameAudioEvents
    {
        public static event Action ItemReceived;
        public static event Action TimerWarning;
        public static event Action<LoopEndReason> LoopEnded;
        public static event Action PlayerReady;

        public static void NotifyItemReceived() => ItemReceived?.Invoke();
        public static void NotifyTimerWarning() => TimerWarning?.Invoke();
        public static void NotifyLoopEnded(LoopEndReason reason) => LoopEnded?.Invoke(reason);
        public static void NotifyPlayerReady() => PlayerReady?.Invoke();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            ItemReceived = null;
            TimerWarning = null;
            LoopEnded = null;
            PlayerReady = null;
        }
    }
}
