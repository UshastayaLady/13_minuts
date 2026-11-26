using System;
using UnityEngine;
using System.Collections;

public class LoaderDialogue : MonoBehaviour
{
    [SerializeField] private DatabaseDialogue _database;
    [SerializeField] private DialogueManager _controller;

    private NpcDialogue _activeNpc;
    private bool _isLoading;
    private Action<bool> _onCompleted;

    private void OnEnable()
    {
        if (_controller != null)
            _controller.NextDialogueRequested += OnNextDialogueRequested;
    }

    private void OnNextDialogueRequested(int npcId, string dialogueId)
    {
        if (_activeNpc == null || _activeNpc.NpcId != npcId)
            return;

        _activeNpc.SetDialogue(dialogueId);
    }

    private IEnumerator LoadAndStart(NpcDialogue npc, int npcId, string dialogueId, string address)
    {
        _isLoading = true;

        ResourceRequest request = Resources.LoadAsync<Dialogue>(address);

        yield return request;

        Dialogue dialogue = request.asset as Dialogue;

        if (dialogue == null)
        {
            Debug.LogError($"Не удалось загрузить диалог по адресу '{address}'.", this);

            CompleteLoading(false);
            yield break;
        }

        if (dialogue.NpcId != npcId || dialogue.DialogueId != dialogueId)
        {
            Debug.LogError($"Ключи загруженного диалога не совпадают с запросом " + $"{npcId}/{dialogueId}.", dialogue);

            CompleteLoading(false);
            yield break;
        }

        bool started = false;

        if (npc != null && _controller != null)
        {
            _activeNpc = npc;

            started = _controller.StartDialogue(dialogue);

            if (!started)
                _activeNpc = null;
        }

        CompleteLoading(started);
    }

    public void StartDialogue(NpcDialogue npc, Action<bool> onCompleted = null)
    {
        if (!isActiveAndEnabled || _isLoading || npc == null || !npc.CanStartDialogue || _controller == null || _controller.IsRunning || _database == null)
        {
            onCompleted?.Invoke(false);
            return;
        }

        if (!_database.TryGetAddress(npc.NpcId, npc.CurrentDialogueId, out string address))
        {
            Debug.LogError($"Dialogue {npc.NpcId}/{npc.CurrentDialogueId} was not found.", npc);
            onCompleted?.Invoke(false);
            return;
        }

        _onCompleted = onCompleted;
        StartCoroutine(LoadAndStart(npc, npc.NpcId, npc.CurrentDialogueId, address));
    }

    private void CompleteLoading(bool started)
    {
        _isLoading = false;
        var callback = _onCompleted;
        _onCompleted = null;
        callback?.Invoke(started);
    }

    private void OnDisable()
    {
        if (_controller != null)
            _controller.NextDialogueRequested -= OnNextDialogueRequested;

        StopAllCoroutines();
        CompleteLoading(false);
    }
}
