using System;
using System.Collections.Generic;
using UnityEngine;

public class DeathСounterManager : MonoBehaviour
{
    [Serializable]
    private class DeathEvent
    {
        [Min(1)] public int RequiredDeaths = 1;
        public ItemPastEvent Event;
    }

    [SerializeField] private List<DeathEvent> _deathEvents = new();
    private int _countDeath;
    public static DeathСounterManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterDeath()
    {
        _countDeath++;
        DiaryPastEvents diary = DiaryPastEvents.Instance;
        if (diary == null) diary = new GameObject("DiaryPastEvents").AddComponent<DiaryPastEvents>();

        foreach (DeathEvent entry in _deathEvents)
        {
            if (entry == null || entry.Event == null || _countDeath < entry.RequiredDeaths || diary.WasEverCompleted(entry.Event)) continue;
            diary.RegisterEvent(entry.Event);
            diary.SetStatus(entry.Event, IventPastEventStatus.Completed);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
