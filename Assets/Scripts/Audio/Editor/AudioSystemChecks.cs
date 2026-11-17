using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace GameAudio.Editor
{
    public static class AudioSystemChecks
    {
        // Run only in a separate batch editor; never touches the user's open scene.
        public static void RunBatch()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use a batch editor for these checks.");
            var config = Resources.Load<AudioConfiguration>("AudioConfiguration");
            Require(config != null && config.Music != null, "Configuration and playlist import");
            Require(config.ButtonClick != null && config.ItemReceived != null && config.Death != null &&
                config.TimerWarning != null && config.TimeExpired != null && config.Respawn != null, "Event asset references");

            var sound = ScriptableObject.CreateInstance<SoundDefinition>();
            var timerObject = new GameObject("Audio timer check");
            var inventoryObject = new GameObject("Audio inventory check");
            var item = ScriptableObject.CreateInstance<ItemForInventory>();
            int warnings = 0, expired = 0, received = 0;
            Action warningHandler = () => warnings++;
            Action itemHandler = () => received++;
            GameAudioEvents.TimerWarning += warningHandler;
            GameAudioEvents.ItemReceived += itemHandler;
            try
            {
                Require(sound.PickClip() == null, "Empty sound is safe");
                sound.Clips = new AudioClip[] { null, null };
                Require(sound.PickClip() == null, "Null clip entries are safe");
                var timer = timerObject.AddComponent<TimerManager>();
                timer.TimeUp += () => expired++;
                Set(timer, "_timeGame", 13d);
                Invoke(timer, "TimerRestart");
                Require(timer.GetTime() == 13, "Timer starts with actual remaining time");
                Set(timer, "_timeStart", Time.realtimeSinceStartupAsDouble - 8.5d);
                Invoke(timer, "TimerRun");
                Invoke(timer, "TimerRun");
                Require(warnings == 1 && expired == 0, "Five-second warning occurs once");
                Set(timer, "_timeStart", Time.realtimeSinceStartupAsDouble - 14d);
                Invoke(timer, "TimerRun");
                Invoke(timer, "TimerRun");
                Require(warnings == 1 && expired == 1, "Expiration occurs once");
                Invoke(timer, "TimerRestart");
                Set(timer, "_timeStart", Time.realtimeSinceStartupAsDouble - 14d);
                Invoke(timer, "TimerRun");
                Require(warnings == 1 && expired == 2, "Skipped threshold does not play a late warning");
                Invoke(timer, "TimerRestart");
                Set(timer, "_timeStart", Time.realtimeSinceStartupAsDouble - 8.5d);
                Invoke(timer, "TimerRun");
                Require(warnings == 2, "Warning resets for a new cycle");
                var inventory = inventoryObject.AddComponent<InventoryManager>();
                inventory.PutInIventory(null);
                Require(received == 0, "Null inventory item is silent");
                inventory.PutInIventory(item);
                Require(received == 1 && inventory.FindFromIventory(item), "Successful inventory addition emits an event");
                Debug.Log("AUDIO_CHECKS_PASSED");
            }
            finally
            {
                GameAudioEvents.TimerWarning -= warningHandler;
                GameAudioEvents.ItemReceived -= itemHandler;
                UnityEngine.Object.DestroyImmediate(timerObject);
                UnityEngine.Object.DestroyImmediate(inventoryObject);
                UnityEngine.Object.DestroyImmediate(item);
                UnityEngine.Object.DestroyImmediate(sound);
            }
        }
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new Exception("Audio check failed: " + message);
        }
        private static void Set(object target, string name, object value) =>
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static void Invoke(object target, string name) =>
            target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
    }
}
