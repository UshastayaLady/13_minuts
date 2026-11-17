using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    private TimerManager timer;
    private void OnEnable()
    {
        timer = TimerManager.Instance;
        timer.TimeUp += GameEnd;
    }
    private void GameEnd()
    {
        if (DiaryPastEvents.Instance != null)
            DiaryPastEvents.Instance.ResetLoop();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDisable()
    {
        if (!ReferenceEquals(timer, null))
            timer.TimeUp -= GameEnd;

        timer = null;
    }

    public void KillPlayer()
    {
        GameEnd();
    }

}
