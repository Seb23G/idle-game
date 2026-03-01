using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Brief "Saved" flash text that appears at full opacity then fades out over ~1 second.
/// Uses CanvasGroup alpha for smooth fade. Uses unscaledDeltaTime so fade works even if game is paused.
/// Placed on a small text element anchored to bottom-center or bottom-right of the HUD canvas.
/// </summary>
public class SaveIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI savedText;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float displayDuration = 0.3f;
    [SerializeField] private float fadeDuration = 0.7f;

    private Coroutine _fadeCoroutine;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
        savedText.text = "Saved";
    }

    /// <summary>
    /// Show the "Saved" indicator. Cancels any running fade and starts fresh.
    /// </summary>
    public void Show()
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }

        _fadeCoroutine = StartCoroutine(FadeRoutine());
    }

    /// <summary>
    /// Hold at full opacity for displayDuration, then fade out over fadeDuration.
    /// </summary>
    private IEnumerator FadeRoutine()
    {
        canvasGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(displayDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        _fadeCoroutine = null;
    }
}
