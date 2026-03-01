/// <summary>
/// Flat serializable data class for JSON save/load via JsonUtility.
/// All fields must be public for JsonUtility serialization.
/// Prestige fields are placeholders for Phase 3 -- included now so save format is stable.
/// </summary>
[System.Serializable]
public class SaveData
{
    public double gold;
    public double goldPerClick;
    public int[] generatorCounts;
    public string lastSaveTimestamp; // ISO 8601 round-trip format for future offline calc (Phase 3)

    // Phase 3 placeholder fields (serialized but unused until prestige)
    public double prestigeCurrency;
    public double prestigeMultiplier = 1.0;
    public int totalPrestiges;
}
