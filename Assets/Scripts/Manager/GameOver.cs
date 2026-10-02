using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private Timer timer;
    private void OnEnable()
    {
        timer = Timer.Instance;
        timer.TimeUp += GameEnd;
    }
    private void GameEnd()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDisable()
    {
        if (!ReferenceEquals(timer, null))
            timer.TimeUp -= GameEnd;

        timer = null;
    }

}
