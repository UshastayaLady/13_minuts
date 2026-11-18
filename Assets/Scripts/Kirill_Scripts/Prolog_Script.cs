using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class Prolog_Script : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private List<string> my_text = new List<string>();


    void Start()
    {
        StartCoroutine(ShowTexts());
    }

    IEnumerator ShowTexts()
    {
        foreach (string message in my_text)
        {
            text.text = message;

            yield return new WaitForSeconds(5f);
        }

        SceneManager.LoadScene("Develop");
    }
}
