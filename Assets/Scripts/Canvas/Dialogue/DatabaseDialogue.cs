using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueEntry
{
    [SerializeField] private int _npcId;
    [SerializeField] private string _dialogueId;
    [SerializeField] private string _address;

    public int NpcId => _npcId;
    public string DialogueId => _dialogueId;
    public string Address => _address;
}

[CreateAssetMenu(
    fileName = "DialogueDatabase",
    menuName = "Game/Dialogue Database")]
public class DatabaseDialogue : ScriptableObject
{
    [SerializeField] private List<DialogueEntry> _entries = new();

    public bool TryGetAddress(int npcId, string dialogueId, out string address)
    {
        foreach (DialogueEntry entry in _entries)
        {
            if (entry.NpcId == npcId &&
                entry.DialogueId == dialogueId)
            {
                address = entry.Address;
                return !string.IsNullOrWhiteSpace(address);
            }
        }

        address = null;
        return false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        var keys = new HashSet<(int, string)>();

        foreach (DialogueEntry entry in _entries)
        {
            if (entry.NpcId < 0 ||
                string.IsNullOrWhiteSpace(entry.DialogueId) ||
                string.IsNullOrWhiteSpace(entry.Address))
            {
                Debug.LogError(
                    "В каталоге диалогов есть незаполненная запись.",
                    this);

                continue;
            }

            if (!keys.Add((entry.NpcId, entry.DialogueId)))
            {
                Debug.LogError(
                    $"Повтор ключа: {entry.NpcId}/{entry.DialogueId}",
                    this);
            }
        }
    }
#endif
}