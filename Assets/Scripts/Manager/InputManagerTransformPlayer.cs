using UnityEngine;

public class InputManagerTransformPlayer : MonoBehaviour
{
    public static InputManagerTransformPlayer Instance { get; private set; }

    public InputPlayerAction Actions { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Actions = new InputPlayerAction();
    }

    private void OnEnable()
    {
        if (Instance != this)
            return;

        Actions.PlayerTransform.Enable();
    }

    private void OnDisable()
    {
        if (Instance == this)
            Actions.PlayerTransform.Disable();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        Actions.Dispose();
        Instance = null;
    }
}
