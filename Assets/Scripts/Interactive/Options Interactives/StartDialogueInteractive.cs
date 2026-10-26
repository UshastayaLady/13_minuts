using UnityEngine;

[RequireComponent(typeof (NpcDialogue))]
public class StartDialogueInteractive : Interactive
{
    [SerializeField] private NpcDialogue _npc;
    [SerializeField] private LoaderDialogue _loader;

    public override MouseVariant CursorVariant => MouseVariant.Dialogie;

    protected override void StartInteractive()
    {
        if (_npc == null || _loader == null)
        {
            Debug.LogError("Не назначены NPC или загрузчик диалогов.", this);

            return;
        }

        _loader.StartDialogue(_npc);
    }
}
