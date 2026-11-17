using UnityEngine;

[CreateAssetMenu(fileName = "SetObjectActiveAction", menuName = "Game/Actions/Set Object Active")]
public class SetObjectActiveAction : RealityAction
{
    [SerializeField] private string _targetId;
    [SerializeField] private bool _active = true;

    public override bool Execute()
    {
        if (string.IsNullOrWhiteSpace(_targetId))
        {
            Debug.LogError("Не указан ID объекта.", this);
            return false;
        }

        var targets = Object.FindObjectsByType<RealityTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        RealityTarget target = null;

        foreach (var candidate in targets)
        {
            if (candidate.Id != _targetId)
                continue;

            if (target != null)
            {
                Debug.LogError($"Найдено несколько объектов с ID '{_targetId}'. ID должен быть уникальным.", this);
                return false;
            }

            target = candidate;
        }

        if (target == null)
        {
            Debug.LogError($"Объект с ID '{_targetId}' не найден.", this);
            return false;
        }

        target.gameObject.SetActive(_active);
        return true;
    }
}