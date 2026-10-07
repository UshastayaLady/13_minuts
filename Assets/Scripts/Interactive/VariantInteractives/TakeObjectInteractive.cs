using UnityEngine;

public class TakeObjectInteractive : Interactive
{
    public override void LaunchingInteractive()
    {
        if (_inputMouse.PlayerInteractive.MouseDown.WasPressedThisFrame())
        {
            Debug.Log("Я подбираю объект");
        }
    }
}
