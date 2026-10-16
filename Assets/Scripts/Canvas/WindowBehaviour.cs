using UnityEngine;

public enum WindowInputRequest
{
    None,
    Open,
    Close
}

public enum WindowCloseReason
{
    RepeatedInput,
    GroupReplacement,
    ExternalCompletion
}

public abstract class WindowBehaviour : ScriptableObject
{
    public abstract WindowInputRequest GetInputRequest(bool isOpen);

    public abstract bool CanClose(WindowCloseReason reason);
}