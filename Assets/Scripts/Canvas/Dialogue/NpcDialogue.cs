using UnityEngine;

public class NpcDialogue : MonoBehaviour
{
    [SerializeField] private int _npcId;
    [Tooltip("Ключ разговора, который будет загружен при взаимодействии.")]
    [SerializeField] private string _currentDialogueId;
    [SerializeField] private StartDialogueInteractive _interactive;

    public int NpcId => _npcId;
    public string CurrentDialogueId => _currentDialogueId;
    public bool CanStartDialogue => !string.IsNullOrWhiteSpace(_currentDialogueId);

    private void Start()
    {
        UpdateInteraction();
    }

    private void UpdateInteraction()
    {
        if (_interactive != null)
            _interactive.enabled = CanStartDialogue;
    }

    public bool TrySetDialogue(string dialogueId)
    {
        if (string.IsNullOrWhiteSpace(dialogueId))
        {
            Debug.LogError(
                $"NPC {_npcId}: не задан ключ диалога.",
                this);

            return false;
        }

        _currentDialogueId = dialogueId;
        return true;
    }

    public void SetDialogue(string dialogueId)
    {
        _currentDialogueId = dialogueId;
        UpdateInteraction();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_npcId < 0)
        {
            Debug.LogError("NPC-ID должен быть положительным.", this);
        }        
    }
    #endif
}
