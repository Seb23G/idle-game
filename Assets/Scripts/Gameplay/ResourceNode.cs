using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Clickable resource node with scale bounce animation.
/// Requires a Collider2D on the same GameObject and Physics2DRaycaster on the Camera
/// to receive IPointerClickHandler events.
/// </summary>
public class ResourceNode : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private AnimationCurve bounceCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.3f, 0.85f),
        new Keyframe(0.7f, 1.08f),
        new Keyframe(1f, 1f)
    );

    [SerializeField]
    private float bounceDuration = 0.15f;

    private Coroutine _bounceCoroutine;
    private Vector3 _baseScale;

    private void Start()
    {
        _baseScale = transform.localScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Convert screen position to world position for floating number spawn point
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        worldPos.z = 0f;

        GameManager.Instance.AddGold(GameManager.Instance.GoldPerClick, worldPos);

        // Restart bounce if already running (supports rapid clicking)
        if (_bounceCoroutine != null)
        {
            StopCoroutine(_bounceCoroutine);
        }

        _bounceCoroutine = StartCoroutine(BounceRoutine());
    }

    private IEnumerator BounceRoutine()
    {
        float elapsed = 0f;

        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / bounceDuration);
            float curveValue = bounceCurve.Evaluate(t);
            transform.localScale = _baseScale * curveValue;
            yield return null;
        }

        // Snap to exact base scale after animation completes
        transform.localScale = _baseScale;
        _bounceCoroutine = null;
    }
}
