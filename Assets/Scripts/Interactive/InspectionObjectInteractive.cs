using UnityEngine;

public class InspectionObjectInteractive : Interactive
{
    public override void LaunchingInteractive()
    {
        if (_inputMouse.PlayerInteractive.MouseDown.WasPressedThisFrame())
        {            
            Debug.Log("Я осматриваю объект");
        }
    }
}
