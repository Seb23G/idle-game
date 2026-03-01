using UnityEngine;

/// <summary>
/// Singleton manager for all generator runtime state.
/// Handles purchases, production calculation, and owned count tracking.
/// Assign GeneratorData ScriptableObjects in the Inspector, or leave empty to use built-in defaults.
/// </summary>
public class GeneratorManager : MonoBehaviour
{
    public static GeneratorManager Instance { get; private set; }

    [SerializeField] private GeneratorData[] generators; // assign all 10 in Inspector

    private int[] ownedCounts;

    /// <summary>Read-only access to generator definitions.</summary>
    public GeneratorData[] Generators => generators;

    /// <summary>Number of generator types available.</summary>
    public int GeneratorCount => generators.Length;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // If no ScriptableObject assets assigned in Inspector, create defaults programmatically
        if (generators == null || generators.Length == 0)
        {
            CreateDefaultGenerators();
        }

        ownedCounts = new int[generators.Length];
    }

    /// <summary>
    /// Attempt to purchase one unit of the generator at the given index.
    /// Returns true if purchase succeeded, false if unaffordable or invalid index.
    /// </summary>
    public bool TryPurchase(int index)
    {
        if (index < 0 || index >= generators.Length)
            return false;

        double cost = generators[index].GetCost(ownedCounts[index]);

        if (GameManager.Instance.Gold < cost)
            return false;

        GameManager.Instance.SpendGold(cost);
        ownedCounts[index]++;
        RecalculateGoldPerSecond();
        GameEvents.GeneratorPurchased(index, ownedCounts[index]);

        return true;
    }

    /// <summary>
    /// Recalculates total GoldPerSecond from all owned generators and updates GameManager.
    /// </summary>
    public void RecalculateGoldPerSecond()
    {
        double total = 0;
        for (int i = 0; i < generators.Length; i++)
        {
            total += generators[i].GetProduction(ownedCounts[i]);
        }
        GameManager.Instance.GoldPerSecond = total;
    }

    /// <summary>
    /// Returns the owned count for a specific generator index.
    /// </summary>
    public int GetOwnedCount(int index)
    {
        if (index < 0 || index >= ownedCounts.Length)
            return 0;
        return ownedCounts[index];
    }

    /// <summary>
    /// Returns a copy of all owned counts (for save system serialization).
    /// Returns a clone to prevent external mutation.
    /// </summary>
    public int[] GetOwnedCounts()
    {
        return (int[])ownedCounts.Clone();
    }

    /// <summary>
    /// Sets owned counts from loaded save data. Validates array length.
    /// After setting, recalculates GoldPerSecond to sync passive income.
    /// </summary>
    public void SetOwnedCounts(int[] counts)
    {
        if (counts == null || counts.Length != generators.Length)
        {
            Debug.LogWarning($"SetOwnedCounts: expected array of length {generators.Length}, got {counts?.Length ?? 0}. Ignoring.");
            return;
        }

        ownedCounts = (int[])counts.Clone();
        RecalculateGoldPerSecond();
    }

    /// <summary>
    /// Creates 10 default fantasy-themed generators programmatically.
    /// Used as fallback when no ScriptableObject assets are assigned in the Inspector.
    /// </summary>
    [Header("Fallback (used if no ScriptableObjects assigned)")]
    [SerializeField] private bool _useFallbackLabel; // exists only for Inspector labeling

    private void CreateDefaultGenerators()
    {
        generators = new GeneratorData[10];

        generators[0] = CreateGenerator("Goblin Pickaxe", "A rusty pickaxe wielded by a tireless goblin", 10, 0.1);
        generators[1] = CreateGenerator("Dwarven Miner", "A stout dwarf who knows every vein of ore", 100, 1);
        generators[2] = CreateGenerator("Elven Enchanter", "Weaves magic to draw gold from the earth", 1100, 8);
        generators[3] = CreateGenerator("Alchemist's Lab", "Transmutes base metals into gleaming gold", 12000, 47);
        generators[4] = CreateGenerator("Dragon Hatchery", "Young dragons sniff out treasure hoards", 130000, 260);
        generators[5] = CreateGenerator("Arcane Tower", "A tower of sorcery that conjures wealth", 1400000, 1400);
        generators[6] = CreateGenerator("Phoenix Forge", "Eternal flames smelt gold from raw chaos", 20000000, 7800);
        generators[7] = CreateGenerator("Titan Quarry", "Giants carve mountains for their hidden gold", 330000000, 44000);
        generators[8] = CreateGenerator("Celestial Mine", "Stars themselves yield precious ore", 5100000000, 260000);
        generators[9] = CreateGenerator("World Tree", "The cosmic tree whose roots tap infinite wealth", 75000000000, 1600000);
    }

    private GeneratorData CreateGenerator(string name, string desc, double cost, double production)
    {
        var gen = ScriptableObject.CreateInstance<GeneratorData>();
        gen.displayName = name;
        gen.description = desc;
        gen.baseCost = cost;
        gen.baseProduction = production;
        gen.costMultiplier = 1.15f;
        return gen;
    }
}
