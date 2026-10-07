using UnityEngine;

public class TakeObjectInteractive : Interactive
{
    protected override void StartInteractive()
    {
    //    if (!_inputMouse.PlayerInteractive.Inspect.WasPressedThisFrame())
    //        return;

        Debug.Log("Я подбираю объект");
    }
}
