using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private ChangeSceneAction _action;

    public void LoadScene()
    {
        if (_action == null)
        {
            Debug.LogError("Не назначено действие перехода.", this);
            return;
        }

        _action.Execute();
    }
}