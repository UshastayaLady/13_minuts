using System.Collections;
using UnityEngine;

public class StartDialogueOnGameStart : MonoBehaviour
{
    [SerializeField] private LoaderDialogue _loader;
    [SerializeField] private NpcDialogue _npc;

    private IEnumerator Start()
    {
        // Даём остальным объектам сцены выполнить Start.
        yield return null;

        if (_loader == null || _npc == null)
        {
            Debug.LogError("Не назначены загрузчик диалогов или NPC.", this);
            yield break;
        }

        _loader.StartDialogue(_npc);
    }
}