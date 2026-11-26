using System.Collections;
using UnityEngine;

public class StartDialogueOnGameStart : MonoBehaviour
{
    [SerializeField] private LoaderDialogue _loader;
    [SerializeField] private NpcDialogue _npc;
    [SerializeField] private InputManagerTransformPlayer _input;

    private bool _finished;

    private void Awake()
    {
        if (_input == null)
            _input = FindAnyObjectByType<InputManagerTransformPlayer>();

        if (_input == null)
        {
            Debug.LogError("Не найден InputManagerTransformPlayer.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (!_finished && _input != null)
            _input.SetBlocked(this, true);
    }

    private IEnumerator Start()
    {
        // NPC должны завершить Start; ввод уже заблокирован в OnEnable.
        yield return null;

        if (_loader == null || !_loader.isActiveAndEnabled || _npc == null)
        {
            OnDialogueLoaded(false);
            yield break;
        }

        _loader.StartDialogue(_npc, OnDialogueLoaded);
    }

    private void OnDialogueLoaded(bool started)
    {
        _finished = true;
        if (_input != null)
            _input.SetBlocked(this, false);

        if (!started)
            Debug.LogError("Стартовый диалог не удалось открыть.", this);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        _finished = true;
        if (_input != null)
            _input.SetBlocked(this, false);
    }
}
