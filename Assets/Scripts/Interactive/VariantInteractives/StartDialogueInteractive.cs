using UnityEngine;

public class StartDialogueInteractive : Interactive
{
    protected override void StartInteractive()
    {
        //if (!_inputMouse.PlayerInteractive.Inspect.WasPressedThisFrame())
        //    return;

        Debug.Log("Я начинаю диалог");
    }
}
