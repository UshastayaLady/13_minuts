using System.Collections.Generic;
using UnityEngine;

public enum IventPastEventStatus
{
    [Tooltip("Статус: ждёт выполнения. Только данный статус можно поменять!")]
    WaitingCompletion,
    [Tooltip("Статус: выполнено. Данный статус поменять нельзя!")]
    Completed,
    [Tooltip("Статус: нельзя выполнить. Данный статус поменять нельзя! Закрывает какую-то ветку событий.")]
    impossiblePerform
}

public class DiaryPastEvents : MonoBehaviour
{

    [SerializeField] private List<ItemPastEvent> _events = new();

    private readonly Dictionary<ItemPastEvent, IventPastEventStatus> _pastEvents = new();
    private readonly HashSet<ItemPastEvent> _everCompleted = new();

    public static DiaryPastEvents Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var item in _events)
        {
            if (item != null)
                _pastEvents.TryAdd(item, IventPastEventStatus.WaitingCompletion);
        }
    }

    public void RegisterEvent(ItemPastEvent item)
    {
        if (item == null) return;
        if (!_events.Contains(item)) _events.Add(item);
        _pastEvents.TryAdd(item, IventPastEventStatus.WaitingCompletion);
    }

    public bool SetStatus(ItemPastEvent item, IventPastEventStatus status)
    {
        if (!TryGetStatus(item, out var currentStatus) || currentStatus != IventPastEventStatus.WaitingCompletion)
            return false;

        _pastEvents[item] = status;

        if (status == IventPastEventStatus.Completed)
            _everCompleted.Add(item);

        return true;
    }

    public void ResetLoop()
    {
        foreach (var item in _events)
        {
            if (item != null && _pastEvents.ContainsKey(item))
                _pastEvents[item] = IventPastEventStatus.WaitingCompletion;
        }
    }

    public bool WasEverCompleted(ItemPastEvent item)
    {
        return item != null && _everCompleted.Contains(item);
    }

    public bool TryGetStatus(ItemPastEvent item, out IventPastEventStatus status)
    {
        status = default;

        return item != null && _pastEvents.TryGetValue(item, out status);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
