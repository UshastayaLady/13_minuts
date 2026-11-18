using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "ChangeSceneAction", menuName = "Game/Actions/Change Scene")]
public class ChangeSceneAction : RealityAction
{
    [Tooltip("Название или путь сцены, добавленной в сборку.")]
    [SerializeField] private string _nameScene;

    public override bool Execute()
    {
        if (string.IsNullOrWhiteSpace(_nameScene))
        {
            Debug.LogError("Не указана сцена для перехода.", this);
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(_nameScene))
        {
            Debug.LogError($"Сцена '{_nameScene}' недоступна. Проверь список сцен сборки.", this);
            return false;
        }

        SceneManager.LoadScene(_nameScene);
        return true;
    }
}