using System.Collections.Generic;
using UnityEngine;


public enum DialogueEndAction
{
    ContinueDialogue, // Перейти к следующему ноду
    Finish,            // Закончить, разрешить повторный запуск
    FinishPermanently  // Закончить и больше не запускать
}

[System.Serializable]
public class Answer
{
    [SerializeField] private string _requiredActionId;
    [SerializeField] private string _text;
    [Header("Пока поле DialogueEvent оставляй пустым, так как он не реализован!")]
    [SerializeField] private List<DialogueEvent> _events = new();
    [Tooltip("Если есть условие, то пропиши его название из журнала действий, иначе оставляй пустым => условие не нужно")]
    [SerializeField] private DialogueEndAction _action;
    [SerializeField] private int _toNode;

    public string RequiredActionId => _requiredActionId;
    public string Text => _text;    
    public IReadOnlyList<DialogueEvent> Events => _events;
    public DialogueEndAction Action => _action;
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



[CreateAssetMenu(fileName = "Dialogue", menuName = "Game/Dialogue")]
public class Dialogue : ScriptableObject
{
    [Tooltip("Ключ диалога должен быть уникальным в пределах одного NPC.")]
    [SerializeField] private string _npcId;
    [Tooltip("Имя может быть разным, поиск будет осуществляться по ключу.")]
    [SerializeField] private string _npsName;
    [Tooltip("Название диалога для ВНУТРЕННЕГО поиска и уникальный ключ.")]
    [SerializeField] private string _dialogueId;
    [SerializeField] private List<Node> _nodes = new List<Node>();

    public string NpcId => _npcId;
    public string NpsName => _npsName;
    public string DialogueId => _dialogueId;
    public IReadOnlyList<Node> Nodes => _nodes;
}
