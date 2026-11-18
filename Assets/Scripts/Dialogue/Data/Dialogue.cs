using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Определяет, за какой период проверять выполнение необходимого события.</summary>
public enum EventCheckScope
{
    /// <summary>Событие должно иметь статус Completed в текущем цикле.</summary>
    CurrentLoop,
    /// <summary>Событие должно быть выполнено хотя бы один раз за все циклы.</summary>
    EverCompleted
}

/// <summary>Определяет действие после выбора ответа.</summary>
public enum DialogueEndAction
{
    /// <summary>Перейти к указанному узлу текущего диалога.</summary>
    ContinueDialogue,
    /// <summary>Завершить текущий диалог.</summary>
    Finish,
    /// <summary>Завершить текущий диалог и запросить назначение следующего диалога NPC.</summary>
    FinishAndSetNext
}

[Serializable]
public class Answer
{
    [Tooltip("Событие, необходимое для появления ответа")]
    [SerializeField] private ItemPastEvent _requiredEvent;
    [Tooltip("Проверка необходимого события: CurrentLoop — выполнено в текущем цикле; EverCompleted — выполнено хотя бы раз за все циклы. Если событие не указано, проверка не нужна.")]
    [SerializeField] private EventCheckScope _eventCheckScope;

    [Tooltip("Предмет, необходимый для появления ответа")]
    [SerializeField] private ItemForInventory _requiredItem;

    [Header("Ключ ответа в таблице диалога")]
    [SerializeField] private string _textKey;

    [Header("Действия после выбора")]
    [SerializeField] private List<RealityAction> _events = new();
    [Tooltip("Действие после выбора ответа: ContinueDialogue — перейти к узлу To Node; Finish — завершить диалог; FinishAndSetNext — завершить диалог и запросить назначение NPC диалога с ID из Next Dialogue Id.")]
    [SerializeField] private DialogueEndAction _action;
    [Tooltip("ID следующего диалога NPC. Используется только при FinishAndSetNext.")]
    [SerializeField] private string _nextDialogueId;
    [Tooltip("ID узла для перехода в текущем диалоге. Используется только при ContinueDialogue.")]
    [SerializeField] private int _toNode;

    public ItemPastEvent RequiredEvent => _requiredEvent;
    public EventCheckScope EventCheckScope => _eventCheckScope;
    public ItemForInventory RequiredItem => _requiredItem;

    public string TextKey => _textKey;

    public IReadOnlyList<RealityAction> Events => _events;
    public DialogueEndAction Action => _action;
    public string NextDialogueId => _nextDialogueId;
    public int ToNode => _toNode;
}

[Serializable]
public class Node
{
    [SerializeField] private int _idNode;

    [Tooltip("Ключ реплики NPC в таблице диалога.")]
    [SerializeField] private string _npsTextKey;

    [SerializeField] private List<Answer> _answers = new();

    public int IdNode => _idNode;
    public string NpsTextKey => _npsTextKey;
    public IReadOnlyList<Answer> Answers => _answers;
}

[CreateAssetMenu(fileName = "Dialogue", menuName = "Game/Dialogue/Dialogue")]
public class Dialogue : ScriptableObject
{
    [Header("Идентификаторы")]
    [SerializeField] private int _npcId;
    [SerializeField] private string _dialogueId;

    [Header("Локализация")]
    [SerializeField] private LocalizationTable _localizationTable;

    [Tooltip("Ключ имени NPC в таблице.")]
    [SerializeField] private string _npsNameKey;

    [Header("Узлы")]
    [SerializeField] private List<Node> _nodes = new();
    [SerializeField] private int _startNodeId;

    public int NpcId => _npcId;
    public string DialogueId => _dialogueId;
    public string NpsNameKey => _npsNameKey;

    public LocalizationTable LocalizationTable => _localizationTable;
    public IReadOnlyList<Node> Nodes => _nodes;
    public int StartNodeId => _startNodeId;

    public bool TryGetNode(int nodeId, out Node result)
    {
        foreach (Node node in _nodes)
        {
            if (node != null && node.IdNode == nodeId)
            {
                result = node;
                return true;
            }
        }

        result = null;
        return false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_npcId < 0)
            Debug.LogError("NPC-ID не может быть отрицательным.", this);

        if (string.IsNullOrWhiteSpace(_dialogueId))
            Debug.LogError("Не указан идентификатор диалога.", this);

        if (_localizationTable == null)
            Debug.LogError("Не назначена таблица переводов диалога.", this);

        if (string.IsNullOrWhiteSpace(_npsNameKey))
            Debug.LogError("Не указан ключ имени NPC.", this);

        var nodeIds = new HashSet<int>();

        foreach (Node node in _nodes)
        {
            if (node == null)
            {
                Debug.LogError("В списке узлов есть пустой элемент.", this);
                continue;
            }

            if (node.IdNode < 0)
            {
                Debug.LogError($"Отрицательный ID узла: {node.IdNode}.", this);
            }

            if (!nodeIds.Add(node.IdNode))
            {
                Debug.LogError($"Повторяющийся ID узла: {node.IdNode}.", this);
            }

            if (string.IsNullOrWhiteSpace(node.NpsTextKey))
            {
                Debug.LogError($"У узла {node.IdNode} не указан ключ реплики.", this);
            }
        }

        if (!nodeIds.Contains(_startNodeId))
        {
            Debug.LogError($"Стартовый узел {_startNodeId} не найден.", this);
        }

        foreach (Node node in _nodes)
        {
            if (node == null)
                continue;

            foreach (Answer answer in node.Answers)
            {
                if (answer == null)
                {
                    Debug.LogError($"В узле {node.IdNode} есть пустой ответ.", this);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(answer.TextKey))
                {
                    Debug.LogError($"В узле {node.IdNode} не указан ключ ответа.", this);
                }

                if (answer.Action == DialogueEndAction.ContinueDialogue && !nodeIds.Contains(answer.ToNode))
                {
                    Debug.LogError($"Ответ в узле {node.IdNode} ведёт " + $"к отсутствующему узлу {answer.ToNode}.", this);
                }

                if (answer.Action == DialogueEndAction.FinishAndSetNext && string.IsNullOrWhiteSpace(answer.NextDialogueId))
                {
                    Debug.LogError($"В узле {node.IdNode} не указан ID следующего диалога.", this);
                }
            }
        }
    }
#endif
}
