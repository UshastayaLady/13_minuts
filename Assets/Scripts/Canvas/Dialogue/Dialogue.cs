using System.Collections.Generic;
using UnityEngine;

public enum EventCheckScope
{
    CurrentLoop,
    EverCompleted
}

public enum DialogueEndAction
{
    ContinueDialogue,  // Перейти к следующему ноду
    Finish,            // Закончить, разрешить повторный запуск
    FinishAndSetNext   // Закончить и назначить следующий диалог NPC
}

[System.Serializable]
public class Answer
{
    [Tooltip("Если есть условие, то пропиши его название из журнала действий, иначе оставляй пустым => условие не нужно")]
    [SerializeField] private ItemPastEvent _requiredEvent;
    [SerializeField] private EventCheckScope _eventCheckScope;

    [Tooltip("Предмет, необходимый для появления ответа. Пусто — не требуется.")]
    [SerializeField] private ItemForInventory _requiredItem;

    [SerializeField, TextArea] private string _text;

    [Header("Пока поле DialogueEvent оставляй пустым, так как он не реализован!")]
    [SerializeField] private List<RealityAction> _events = new();  
    [SerializeField] private DialogueEndAction _action;
    [SerializeField] private string _nextDialogueId;
    [SerializeField] private int _toNode;

    public ItemPastEvent RequiredEvent => _requiredEvent;    public EventCheckScope EventCheckScope => _eventCheckScope;
    public ItemForInventory RequiredItem => _requiredItem;
    public string Text => _text;    
    public IReadOnlyList<RealityAction> Events => _events;
    public DialogueEndAction Action => _action;
    public string NextDialogueId => _nextDialogueId;
    public int ToNode => _toNode;
}

[System.Serializable]
public class Node
{
    [SerializeField] private int _idNode;
    [SerializeField, TextArea] private string _npsText;
    [SerializeField] private List<Answer> _answers = new();

    public int IdNode => _idNode;
    public string NpsText => _npsText;
    public IReadOnlyList<Answer> Answers => _answers;
}



[CreateAssetMenu(fileName = "Dialogue", menuName = "Game/Dialogue/Dialogue")]
public class Dialogue : ScriptableObject
{
    [Tooltip("Ключ диалога должен быть уникальным в пределах одного NPC.")]
    [SerializeField] private int _npcId;
    [Tooltip("Имя может быть разным, поиск будет осуществляться по ключу.")]
    [SerializeField] private string _npsName;
    [Tooltip("Название диалога для ВНУТРЕННЕГО поиска и уникальный ключ.")]
    [SerializeField] private string _dialogueId;
    [SerializeField] private List<Node> _nodes = new List<Node>();
    [SerializeField] private int _startNodeId;

    public int NpcId => _npcId;
    public string NpsName => _npsName;
    public string DialogueId => _dialogueId;
    public IReadOnlyList<Node> Nodes => _nodes;
    public int StartNodeId => _startNodeId;

    public bool TryGetNode(int nodeId, out Node result)
    {
        foreach (Node node in _nodes)
        {
            if (node.IdNode == nodeId)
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
        if (_npcId < 0 ||
            string.IsNullOrWhiteSpace(_npsName) ||
            string.IsNullOrWhiteSpace(_dialogueId))
        {
            Debug.LogError("Заполни NPC-ID (> 0), имя NPC и ключ диалога.", this);
        }

        var nodeIds = new HashSet<int>();

        // Сначала собираем ID и проверяем сами узлы
        foreach (Node node in _nodes)
        {
            if (node == null)
            {
                Debug.LogError("В списке есть пустой узел.", this);
                continue;
            }

            if (node.IdNode < 0)
            {
                Debug.LogError($"ID узла не может быть отрицательным: {node.IdNode}.", this);
            }

            if (!nodeIds.Add(node.IdNode))
            {
                Debug.LogError($"Повтор ID узла: {node.IdNode}.", this);
            }

            if (string.IsNullOrWhiteSpace(node.NpsText))
            {
                Debug.LogError($"В узле {node.IdNode} не заполнена реплика NPC.", this);
            }
        }

        if (!nodeIds.Contains(_startNodeId))
        {
            Debug.LogError($"Стартовый узел {_startNodeId} не найден.", this);
        }

        // Затем проверяем переходы, когда все ID уже собраны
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

                if (string.IsNullOrWhiteSpace(answer.Text))
                {
                    Debug.LogError($"В узле {node.IdNode} не заполнен текст ответа.", this);
                }

                if (answer.Action == DialogueEndAction.ContinueDialogue &&
                    !nodeIds.Contains(answer.ToNode))
                {
                    Debug.LogError($"Ответ в узле {node.IdNode} ведёт " +
                        $"в несуществующий узел {answer.ToNode}.", this);
                }                
            }
        }
    }
#endif
}
