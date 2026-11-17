using UnityEngine;

[CreateAssetMenu(fileName = "AddInventoryItemAction", menuName = "Game/Actions/Add Inventory Item")]
public class ChangeDiaryStatusAction : RealityAction
{
    [SerializeField] private ItemPastEvent _event;
    [SerializeField] private IventPastEventStatus _status = IventPastEventStatus.Completed;

    public override bool Execute()
    {
        if (_event == null || DiaryPastEvents.Instance == null)
        {
            Debug.LogError("Ќе назначено событие или отсутствует дневник.", this);
            return false;
        }

        if (!DiaryPastEvents.Instance.SetStatus(_event, _status))
        {
            Debug.LogWarning("—татус событи€ не изменЄн: событие отсутствует в дневнике или уже закрыто.", this);
            return false;
        }

        return true;
    }
}
