using UnityEngine;

public class StartDialogueInteractive : Interactive
{
    public override void LaunchingInteractive()
    {
        if (_inputMouse.PlayerInteractive.MouseDown.WasPressedThisFrame())
        {
            Debug.Log("Я начинаю диалог");
        }
    }
}
