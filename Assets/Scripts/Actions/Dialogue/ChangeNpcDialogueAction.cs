using UnityEngine;

[CreateAssetMenu(fileName = "ChangeNpcDialogueAction", menuName = "Game/Actions/Change NPC Dialogue")]
public class ChangeNpcDialogueAction : RealityAction
{
    [SerializeField] private int _npcId;
    [SerializeField] private string _dialogueId;

    public override bool Execute()
    {
        if (string.IsNullOrWhiteSpace(_dialogueId))
        {
            Debug.LogError("Ќе указан ID нового диалога.", this);
            return false;
        }

        var npcs = Object.FindObjectsByType<NpcDialogue>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        NpcDialogue target = null;

        foreach (var npc in npcs)
        {
            if (npc.NpcId != _npcId)
                continue;

            if (target != null)
            {
                Debug.LogError($"Ќайдено несколько NPC с ID {_npcId}. ID должен быть уникальным.", this);
                return false;
            }

            target = npc;
        }

        if (target == null)
        {
            Debug.LogError($"NPC с ID {_npcId} не найден.", this);
            return false;
        }

        target.SetDialogue(_dialogueId);
        return true;
    }
}