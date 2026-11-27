using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Image _uiGameOver;
    [SerializeField] private float _duration = 1f;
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

        if (InputManagerTransformPlayer.Instance != null)
            InputManagerTransformPlayer.Instance.SetBlocked(this, true);

        _uiGameOver.gameObject.SetActive(true);

        StartCoroutine("RestartScene");        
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

    private IEnumerator RestartScene()
    {
        yield return new WaitForSeconds(_duration);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
