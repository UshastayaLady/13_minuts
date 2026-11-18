using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    private TimerManager timer;
    private bool _ending;
    private void OnEnable()
    {
        timer = TimerManager.Instance;
        if (timer != null) timer.TimeUp += GameEnd;
    }
    private void Start()
    {
        GameAudio.GameAudioEvents.NotifyPlayerReady();
    }

    private void GameEnd()
    {
        EndLoop(GameAudio.LoopEndReason.TimeExpired);
    }

    private void EndLoop(GameAudio.LoopEndReason reason)
    {
        if (_ending) return;
        _ending = true;
        if (DeathСounterManager.Instance != null) DeathСounterManager.Instance.RegisterDeath();
        GameAudio.GameAudioEvents.NotifyLoopEnded(reason);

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
        EndLoop(GameAudio.LoopEndReason.Death);
    }

}
