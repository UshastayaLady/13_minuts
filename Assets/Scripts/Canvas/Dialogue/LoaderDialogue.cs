using UnityEngine;
using System.Collections;

public class LoaderDialogue : MonoBehaviour
{
    [SerializeField] private DatabaseDialogue _database;
    [SerializeField] private DialogueManager _controller;

    private NpcDialogue _activeNpc;
    private bool _isLoading;

    private void OnEnable()
    {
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

            _isLoading = false;
            yield break;
        }

        if (dialogue.NpcId != npcId ||
            dialogue.DialogueId != dialogueId)
        {
            Debug.LogError($"Ключи загруженного диалога не совпадают с запросом " + $"{npcId}/{dialogueId}.", dialogue);

            _isLoading = false;
            yield break;
        }

        if (npc != null)
        {
            _activeNpc = npc;

            bool started = _controller.StartDialogue(dialogue);

            if (!started)
                _activeNpc = null;
        }

        _isLoading = false;
    }

    public void StartDialogue(NpcDialogue npc)
    {
        if (_isLoading)
        {
            Debug.LogWarning("Загрузчик уже занят.", this);
            return;
        }

        if (npc == null)
        {
            Debug.LogError("Не передан NPC.", this);
            return;
        }

        if (!npc.CanStartDialogue)
            return;

        if (_controller == null)
        {
            Debug.LogError("Не назначен менеджер диалога.", this);
            return;
        }

        if (_controller.IsRunning)
        {
            Debug.LogWarning("Менеджер считает, что диалог уже запущен.", this);
            return;
        }

        if (!_database.TryGetAddress(npc.NpcId, npc.CurrentDialogueId, out string address))
        {
            Debug.LogError($"Диалог {npc.NpcId}/{npc.CurrentDialogueId} " + "не найден в каталоге.", npc);

            return;
        }

        StartCoroutine(LoadAndStart(npc, npc.NpcId, npc.CurrentDialogueId, address));
    }

    private void OnDisable()
    {
        _controller.NextDialogueRequested -= OnNextDialogueRequested;
    }
}
