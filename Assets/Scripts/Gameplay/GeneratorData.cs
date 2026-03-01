using UnityEngine;

/// <summary>
/// ScriptableObject defining a single generator type.
/// Contains static data (name, base cost, base production) and formulas for cost scaling and production.
/// Create assets via Assets > Create > IdleGame > Generator.
/// </summary>
[CreateAssetMenu(fileName = "NewGenerator", menuName = "IdleGame/Generator")]
public class GeneratorData : ScriptableObject
{
    public string displayName;
    [TextArea] public string description;
    public double baseCost;
    public double baseProduction; // gold per second per unit
    public float costMultiplier = 1.15f;

    /// <summary>
    /// Returns the cost of the NEXT purchase given the current owned count.
    /// Formula: baseCost * costMultiplier^owned
    /// </summary>
    public double GetCost(int owned)
    {
        return baseCost * System.Math.Pow(costMultiplier, owned);
    }

    /// <summary>
    /// Returns total production from all owned units.
    /// Formula: baseProduction * owned
    /// </summary>
    public double GetProduction(int owned)
    {
        return baseProduction * owned;
    }
}
