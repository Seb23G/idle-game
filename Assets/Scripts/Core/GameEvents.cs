using UnityEngine;

/// <summary>
/// Static event bus for decoupled communication between game systems.
/// No MonoBehaviour needed -- purely static delegates.
/// </summary>
public static class GameEvents
{
    /// <summary>Fired when the gold total changes. Passes the new total.</summary>
    public static event System.Action<double> OnGoldChanged;

    /// <summary>Fired when gold is earned. Passes the amount earned and the world position (for floating number spawn).</summary>
    public static event System.Action<double, Vector3> OnGoldEarned;

    public static void GoldChanged(double newTotal)
    {
        OnGoldChanged?.Invoke(newTotal);
    }

    public static void GoldEarned(double amount, Vector3 worldPos)
    {
        OnGoldEarned?.Invoke(amount, worldPos);
    }

    /// <summary>Fired when a generator is purchased. Passes (generatorIndex, newOwnedCount).</summary>
    public static event System.Action<int, int> OnGeneratorPurchased;

    public static void GeneratorPurchased(int index, int owned)
    {
        OnGeneratorPurchased?.Invoke(index, owned);
    }
}
