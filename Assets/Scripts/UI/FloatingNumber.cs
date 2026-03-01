using UnityEngine;
using UnityEngine.Pool;
using TMPro;

/// <summary>
/// Individual floating number popup. Drifts upward and fades out, then returns to pool.
/// Spawned by FloatingNumberPool on each gold earn event.
/// </summary>
public class FloatingNumber : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float driftSpeed = 80f;
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float randomSpread = 40f;

    private IObjectPool<FloatingNumber> _pool;
    private float _elapsed;

    /// <summary>
    /// Initialize the popup with the earned amount, screen position, and pool reference.
    /// </summary>
    /// <param name="amount">Gold amount earned.</param>
    /// <param name="screenPos">Screen-space position to spawn at.</param>
    /// <param name="pool">Pool to return to when fade completes.</param>
    public void Initialize(double amount, Vector3 screenPos, IObjectPool<FloatingNumber> pool)
    {
        _pool = pool;
        _elapsed = 0f;

        text.text = "+" + NumberFormatter.Format(amount);
        text.color = new Color(1f, 0.84f, 0f); // Gold/yellow color
        canvasGroup.alpha = 1f;

        // Random offset prevents stacking during rapid clicking
        Vector3 offset = new Vector3(
            Random.Range(-randomSpread, randomSpread),
            Random.Range(-10f, 20f),
            0f
        );
        transform.position = screenPos + offset;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;

        // Drift upward
        transform.position += Vector3.up * (driftSpeed * Time.deltaTime);

        // Fade out
        canvasGroup.alpha = 1f - (_elapsed / fadeDuration);

        // Return to pool when fully faded
        if (_elapsed >= fadeDuration)
        {
            _pool.Release(this);
        }
    }
}
