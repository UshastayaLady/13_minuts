using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FadeInImage : MonoBehaviour
{
    [SerializeField] private float duration = 1f;

    private void OnEnable()
    {
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        CanvasGroup group = GetComponent<CanvasGroup>();
        group.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            group.alpha = Mathf.SmoothStep(0f, 1f, progress);
            yield return null;
        }

        group.alpha = 1f;
    }
}