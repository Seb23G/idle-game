using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Object pool manager for floating number popups. Subscribes to OnGoldEarned
/// and spawns pooled FloatingNumber instances at the click position.
/// Attach to the FloatingNumberCanvas GameObject.
/// </summary>
public class FloatingNumberPool : MonoBehaviour
{
    [SerializeField] private FloatingNumber prefab;
    [SerializeField] private Canvas parentCanvas;

    private ObjectPool<FloatingNumber> _pool;
    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = Camera.main;

        _pool = new ObjectPool<FloatingNumber>(
            createFunc: () => Instantiate(prefab, parentCanvas.transform),
            actionOnGet: fn => fn.gameObject.SetActive(true),
            actionOnRelease: fn => fn.gameObject.SetActive(false),
            actionOnDestroy: fn => Destroy(fn.gameObject),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 30
        );
    }

    private void OnEnable()
    {
        GameEvents.OnGoldEarned += HandleGoldEarned;
    }

    private void OnDisable()
    {
        GameEvents.OnGoldEarned -= HandleGoldEarned;
    }

    /// <summary>
    /// Handles OnGoldEarned event: converts world position to screen position
    /// and spawns a pooled floating number popup.
    /// </summary>
    private void HandleGoldEarned(double amount, Vector3 worldPos)
    {
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);
        FloatingNumber fn = _pool.Get();
        fn.Initialize(amount, screenPos, _pool);
    }
}
