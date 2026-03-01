using UnityEngine;

/// <summary>
/// Singleton game state holder. Tracks gold and exposes AddGold for all gold sources.
/// Persists across scene loads via DontDestroyOnLoad.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private double _gold;

    /// <summary>
    /// Current gold total. Setting fires GameEvents.GoldChanged.
    /// </summary>
    public double Gold
    {
        get => _gold;
        private set
        {
            _gold = value;
            GameEvents.GoldChanged(_gold);
        }
    }

    /// <summary>
    /// Passive gold income per second. 0 in Phase 1 (no generators yet).
    /// Set by generator systems in Phase 2.
    /// </summary>
    public double GoldPerSecond { get; set; }

    /// <summary>
    /// Gold earned per click. Defaults to 1. Can be modified by upgrades.
    /// </summary>
    public double GoldPerClick = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Add gold from any source. Fires both GoldChanged (via property) and GoldEarned events.
    /// </summary>
    /// <param name="amount">Amount of gold to add.</param>
    /// <param name="worldPos">World position where gold was earned (for floating number spawn).</param>
    public void AddGold(double amount, Vector3 worldPos)
    {
        Gold += amount;
        GameEvents.GoldEarned(amount, worldPos);
    }
}
