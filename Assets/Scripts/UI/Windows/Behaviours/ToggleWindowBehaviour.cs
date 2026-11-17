using UnityEngine;

[CreateAssetMenu(
    fileName = "ToggleWindowBehaviour",
    menuName = "UI/Windows/Toggle Behaviour")]
public class ToggleWindowBehaviour : WindowBehaviour
{
    public override WindowInputRequest GetInputRequest(bool isOpen)
    {
        return isOpen
            ? WindowInputRequest.Close
            : WindowInputRequest.Open;
    }

    public override bool CanClose(WindowCloseReason reason)
    {
        return true;
    }
}
