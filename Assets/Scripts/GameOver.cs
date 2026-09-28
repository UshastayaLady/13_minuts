using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private void OnEnable()
    {
        Timer.Instance.TimeUp += GameEnd;
    }
    private void GameEnd()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDisable()
    {
        Timer.Instance.TimeUp -= GameEnd;
    }

}
