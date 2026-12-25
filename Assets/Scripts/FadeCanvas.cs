using System.Collections;
using UnityEngine;

/// <summary>
/// Fades a canvas over time using a coroutine and a canvas group
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class FadeCanvas : MonoBehaviour
{
    [Min(0f), Tooltip("Fade duration in seconds.")]
    public float defaultDuration = 1.0f;

    public Coroutine CurrentRoutine { get; private set; }

    private const float QuickFadeDuration = 0.25f;
    private CanvasGroup canvasGroup;
    private bool firstFade = true;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void StartFadeIn()
    {
        StartFade(1f, defaultDuration);
    }

    public void StartFadeOut()
    {
        StartFade(0f, defaultDuration);
    }

    public void QuickFadeIn()
    {
        StartFade(1f, QuickFadeDuration);
    }

    public void QuickFadeOut()
    {
        StartFade(0f, QuickFadeDuration);
    }

    private void StartFade(float targetAlpha, float duration)
    {
        if (CurrentRoutine != null)
        {
            StopCoroutine(CurrentRoutine);
            CurrentRoutine = null;
        }

        // The scene loader requests a fade-out on an initially transparent canvas.
        if (firstFade && targetAlpha == 0f && canvasGroup.alpha == 0f && duration > 0f)
        {
            canvasGroup.alpha = 1f;
        }
        firstFade = false;

        if (duration <= 0f || canvasGroup.alpha == targetAlpha)
        {
            canvasGroup.alpha = targetAlpha;
            return;
        }

        CurrentRoutine = StartCoroutine(Fade(canvasGroup.alpha, targetAlpha, duration));
    }

    private IEnumerator Fade(float startAlpha, float targetAlpha, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            yield return null;
            elapsedTime += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsedTime / duration);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
        }

        canvasGroup.alpha = targetAlpha;
        CurrentRoutine = null;
    }
}
