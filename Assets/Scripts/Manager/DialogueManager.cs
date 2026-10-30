using UnityEngine;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(LoaderDialogue))]
public class DialogueManager : MonoBehaviour
{
    [SerializeField] private ViewDealogue _view;
    [SerializeField] private UIWindow _window;

    private Dialogue _currentDialogue;
    private Node _currentNode;
    private readonly List<Answer> _availableAnswers = new();

    public bool IsRunning => _currentDialogue != null;
    public event Action<int, string> NextDialogueRequested;

    public static DialogueManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        _view.AnswerSelected += OnAnswerSelected;
    }

    private void OnDisable()
    {
        _view.AnswerSelected -= OnAnswerSelected;
    }

    private void OnAnswerSelected(Answer answer)
    {
        if (!IsRunning || answer == null || !_availableAnswers.Contains(answer))
        {
            return;
        }

        if (!IsAnswerAvailable(answer))
        {
            ShowNode(_currentNode);
            return;
        }

        switch (answer.Action)
        {
            case DialogueEndAction.ContinueDialogue:

                if (_currentDialogue.TryGetNode(answer.ToNode, out Node nextNode))
                {
                    ExecuteAnswerEvents(answer);
                    ShowNode(nextNode);
                }
                else
                {
                    Debug.LogError($"Узел {answer.ToNode} не найден.", _currentDialogue);
                }
                break;

            case DialogueEndAction.Finish:
                if (FinishDialogue())
                    ExecuteAnswerEvents(answer);
                break;

            case DialogueEndAction.FinishAndSetNext:
                {
                    int npcId = _currentDialogue.NpcId;
                    string nextDialogueId = answer.NextDialogueId;

                    if (FinishDialogue())
                    {
                        NextDialogueRequested?.Invoke(npcId, nextDialogueId);
                        ExecuteAnswerEvents(answer);
                    }

                    break;
                }
        }
    }

    private bool FinishDialogue()
    {
        if (!IsRunning)
            return false;

        if (!UIWindowsManager.Instance.Complete(_window))
        {
            Debug.LogError("Не удалось закрыть окно диалога.", this);
            return false;
        }

        _view.Clear();

        _currentNode = null;
        _currentDialogue = null;

        return true;
    }

    private void ShowNode(Node node)
    {
        _currentNode = node;
        _availableAnswers.Clear();

        foreach (Answer answer in node.Answers)
        {
            if (IsAnswerAvailable(answer))
                _availableAnswers.Add(answer);
        }

        _view.Show(
            _currentDialogue.NpsName,
            node.NpsText,
            _availableAnswers);
    }

    private bool IsAnswerAvailable(Answer answer)
    {
        if (answer == null)
            return false;

        if (answer.RequiredItem != null && (InventoryManager.Instance == null || !InventoryManager.Instance.FindFromIventory(answer.RequiredItem)))
            return false;

        if (answer.RequiredEvent == null)
            return true;

        var diary = DiaryPastEvents.Instance;

        if (diary == null)
            return false;

        switch (answer.EventCheckScope)
        {
            case EventCheckScope.CurrentLoop:
                return diary.TryGetStatus(answer.RequiredEvent, out var status) && status == IventPastEventStatus.Completed;

            case EventCheckScope.EverCompleted:
                return diary.WasEverCompleted(answer.RequiredEvent);

            default:
                return false;
        }
    }

    private bool ExecuteAnswerEvents(Answer answer)
    {
        foreach (var action in answer.Events)
        {
            if (action == null)
            {
                Debug.LogError("В ответе не назначено действие.", this);
                return false;
            }

            if (!action.Execute())
            {
                Debug.LogWarning($"Не удалось выполнить действие {action.name}.", action);
                return false;
            }
        }

        return true;
    }

    public bool StartDialogue(Dialogue dialogue)
    {
        if (IsRunning || dialogue == null)
            return false;

        if (!dialogue.TryGetNode(dialogue.StartNodeId, out Node startNode))
        {
            Debug.LogError($"Стартовый узел {dialogue.StartNodeId} не найден.", dialogue);

            return false;
        }

        var windows = UIWindowsManager.Instance;

        if (windows == null)
        {
            Debug.LogError("UIWindowsManager.Instance не создан.", this);
            return false;
        }

        if (_window == null)
        {
            Debug.LogError("Не назначено окно диалога.", this);
            return false;
        }

        if (!windows.TryOpen(_window))
        {
            Debug.LogError(
                $"Окно не открылось. " +
                $"Configured: {_window.IsConfigured}, " +
                $"IsOpen: {_window.IsOpen}, " +
                $"Modal: {windows.IsModalOpen}, " +
                $"Overlay: {windows.IsOverlayOpen}",
                this);

            return false;
        }

        _currentDialogue = dialogue;
        ShowNode(startNode);

        return true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
