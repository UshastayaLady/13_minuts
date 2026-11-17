using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RealityActionTrigger : MonoBehaviour
{
    [SerializeField] private RealityAction _action;

    private bool _triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered || !other.CompareTag("Player") || _action == null)
            return;

        _triggered = true;

        if (!_action.Execute())
            _triggered = false;
    }
}