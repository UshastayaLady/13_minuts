using UnityEngine;

public class ObjectHint : MonoBehaviour
{
    [SerializeField] private Sprite _icon;

    public Sprite Icon => _icon;
}