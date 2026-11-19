using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class Prolog_Script : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private LocalizationTable _table;
    [SerializeField] private List<string> _keysText = new List<string>();


    void Start()
    {
        StartCoroutine(ShowTexts());
    }

    IEnumerator ShowTexts()
    {
        foreach (string key in _keysText)
        {

            _text.text = LocalizationManager.Service.GetText(_table, key);
            yield return new WaitForSeconds(5f);
        }

        SceneManager.LoadScene("Develop");
    }
}
