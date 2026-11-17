using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LoaderDialogue))]
public class DialogueManager : MonoBehaviour
{
    [SerializeField] private ViewDealogue _view;
    [SerializeField] private UIWindow _window;

    private Dialogue _currentDialogue;
    private Node _currentNode;

    private readonly List<Answer> _availableAnswers = new();

    public static DialogueManager Instance { get; private set; }

    public bool IsRunning => _currentDialogue != null;

    public event Action<int, string> NextDialogueRequested;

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
        if (Instance != this)
            return;

        if (_view != null)
            _view.AnswerSelected += OnAnswerSelected;

        LocalizationManager.LanguageChanged += RefreshLanguage;
        RefreshLanguage();
    }

    private void OnDisable()
    {
        if (_view != null)
            _view.AnswerSelected -= OnAnswerSelected;

        LocalizationManager.LanguageChanged -= RefreshLanguage;
    }

    public bool StartDialogue(Dialogue dialogue)
    {
        if (IsRunning || dialogue == null)
            return false;

        if (_view == null || _window == null)
        {
            Debug.LogError("Не назначены View или Window диалога.", this);
            return false;
        }

        if (dialogue.LocalizationTable == null)
        {
            Debug.LogError(
                "Не назначена таблица переводов диалога.",
                dialogue);
            return false;
        }

        if (!dialogue.TryGetNode(
            dialogue.StartNodeId,
            out Node startNode))
        {
            Debug.LogError(
                $"Начальный узел {dialogue.StartNodeId} не найден.",
                dialogue);
            return false;
        }

        UIWindowsManager windows = UIWindowsManager.Instance;

        if (windows == null)
        {
            Debug.LogError("UIWindowsManager не найден.", this);
            return false;
        }

        if (!windows.TryOpen(_window))
        {
            Debug.LogError("Не удалось открыть окно диалога.", this);
            return false;
        }

        _currentDialogue = dialogue;
        ShowNode(startNode);

        return true;
    }

    private void ShowNode(Node node)
    {
        if (node == null)
            return;

        _currentNode = node;
        _availableAnswers.Clear();

        foreach (Answer answer in node.Answers)
        {
            if (IsAnswerAvailable(answer))
                _availableAnswers.Add(answer);
        }

        RefreshLanguage();
    }

    private void RefreshLanguage()
    {
        if (!IsRunning || _currentNode == null || _view == null)
            return;

        _view.Show(
            _currentDialogue.GetLocalizedText(
                _currentDialogue.NpsNameKey),
            _currentDialogue.GetLocalizedText(
                _currentNode.NpsTextKey),
            _availableAnswers,
            GetAnswerText);
    }

    private string GetAnswerText(Answer answer)
    {
        return _currentDialogue.GetLocalizedText(answer.TextKey);
    }

    private void OnAnswerSelected(Answer answer)
    {
        if (!IsRunning ||
            answer == null ||
            !_availableAnswers.Contains(answer))
        {
            return;
        }

        UIWindowsManager windows = UIWindowsManager.Instance;

        if (windows == null ||
            windows.IsOverlayOpen ||
            _window == null ||
            !_window.IsOpen)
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
                {
                    if (_currentDialogue.TryGetNode(
                        answer.ToNode,
                        out Node nextNode))
                    {
                        ExecuteAnswerEvents(answer);
                        ShowNode(nextNode);
                    }
                    else
                    {
                        Debug.LogError(
                            $"Узел {answer.ToNode} не найден.",
                            _currentDialogue);
                    }

                    break;
                }

            case DialogueEndAction.Finish:
                {
                    if (FinishDialogue())
                        ExecuteAnswerEvents(answer);

                    break;
                }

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

        UIWindowsManager windows = UIWindowsManager.Instance;

        if (windows == null || !windows.Complete(_window))
        {
            Debug.LogError("Не удалось закрыть окно диалога.", this);
            return false;
        }

        _view.Clear();
        _availableAnswers.Clear();

        _currentNode = null;
        _currentDialogue = null;

        return true;
    }

    private bool IsAnswerAvailable(Answer answer)
    {
        if (answer == null)
            return false;

        if (answer.RequiredItem != null)
        {
            InventoryManager inventory = InventoryManager.Instance;

            if (inventory == null ||
                !inventory.FindFromIventory(answer.RequiredItem))
            {
                return false;
            }
        }

        if (answer.RequiredEvent == null)
            return true;

        DiaryPastEvents diary = DiaryPastEvents.Instance;

        if (diary == null)
            return false;

        switch (answer.EventCheckScope)
        {
            case EventCheckScope.CurrentLoop:
                return diary.TryGetStatus(
                    answer.RequiredEvent,
                    out var status)
                    && status == IventPastEventStatus.Completed;

            case EventCheckScope.EverCompleted:
                return diary.WasEverCompleted(answer.RequiredEvent);

            default:
                return false;
        }
    }

    private bool ExecuteAnswerEvents(Answer answer)
    {
        foreach (RealityAction action in answer.Events)
        {
            if (action == null)
            {
                Debug.LogError("В ответе не назначено действие.", this);
                return false;
            }

            if (!action.Execute())
            {
                Debug.LogWarning(
                    $"Не удалось выполнить действие {action.name}.",
                    action);
                return false;
            }
        }

        return true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}