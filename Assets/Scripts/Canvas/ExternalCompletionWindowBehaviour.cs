using UnityEngine;

[CreateAssetMenu(
    fileName = "ExternalCompletionWindowBehaviour",
    menuName = "UI/Windows/External Completion Behaviour")]
public class ExternalCompletionWindowBehaviour : WindowBehaviour
{
    public override WindowInputRequest GetInputRequest(bool isOpen)
    {
        return isOpen
            ? WindowInputRequest.None
            : WindowInputRequest.Open;
    }

    public override bool CanClose(WindowCloseReason reason)
    {
        return reason == WindowCloseReason.ExternalCompletion;
    }
}