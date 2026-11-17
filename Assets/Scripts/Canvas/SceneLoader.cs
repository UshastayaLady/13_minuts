using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }
}