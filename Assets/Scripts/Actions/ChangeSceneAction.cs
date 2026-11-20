using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(
    fileName = "ChangeSceneAction",
    menuName = "Game/Actions/Change Scene")]
public class ChangeSceneAction : RealityAction
{
    [Tooltip("Имя или путь сцены, включённой в сборку.")]
    [SerializeField] private string _nameScene;

    public override bool Execute()
    {
        if (string.IsNullOrWhiteSpace(_nameScene))
        {
            Debug.LogError("Не указано имя сцены.", this);
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(_nameScene))
        {
            Debug.LogError($"Сцена '{_nameScene}' недоступна. Проверь список сцен сборки.",
                this);
            return false;
        }

        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(_nameScene);

        return true;
    }
}