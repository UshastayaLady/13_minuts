using UnityEngine;

public class StartDialogueInteractive : Interactive
{
    public override MouseVariant CursorVariant => MouseVariant.Dialogie;
    protected override void StartInteractive()
    {
        Debug.Log("Я начинаю диалог");
    }
}
