using UnityEngine;

public class StartAnimationInteractive : Interactive
{
    public override void LaunchingInteractive()
    {
        if (_inputMouse.PlayerInteractive.MouseDown.WasPressedThisFrame())
        {
            Debug.Log("Я начинаю анимацию");
        }
    }
}
