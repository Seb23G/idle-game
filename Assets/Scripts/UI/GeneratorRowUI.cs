using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Individual generator row in the side panel. Shows name, cost, owned count, and production rate.
/// Click/tap the entire row to purchase. Grays out when unaffordable (alpha 0.5).
/// Uses IPointerClickHandler for unified mouse + touch input (same pattern as ResourceNode).
/// </summary>
public class GeneratorRowUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private TextMeshProUGUI productionText;
    [SerializeField] private CanvasGroup canvasGroup;

    private int _generatorIndex;
    private GeneratorData _data;

    /// <summary>
    /// Initialize this row with a generator index and data reference.
    /// Called once by GeneratorPanel when spawning rows.
    /// </summary>
    public void Setup(int index, GeneratorData data)
    {
        _generatorIndex = index;
        _data = data;
        nameText.text = data.displayName;
        RefreshDisplay();
    }

    private void OnEnable()
    {
        GameEvents.OnGoldChanged += OnGoldChanged;
        GameEvents.OnGeneratorPurchased += OnGeneratorPurchased;
    }

    private void OnDisable()
    {
        GameEvents.OnGoldChanged -= OnGoldChanged;
        GameEvents.OnGeneratorPurchased -= OnGeneratorPurchased;
    }

    private void OnGoldChanged(double newGold)
    {
        UpdateAffordability(newGold);
    }

    private void OnGeneratorPurchased(int index, int owned)
    {
        if (index == _generatorIndex)
        {
            RefreshDisplay();
        }
    }

    /// <summary>
    /// Refresh all display text: owned count, cost, production, and affordability state.
    /// Called on setup and after each purchase of this generator.
    /// </summary>
    private void RefreshDisplay()
    {
        int owned = GeneratorManager.Instance.GetOwnedCount(_generatorIndex);
        countText.text = owned.ToString();
        costText.text = NumberFormatter.Format(_data.GetCost(owned));
        productionText.text = NumberFormatter.Format(_data.baseProduction) + "/s";
        UpdateAffordability(GameManager.Instance.Gold);
    }

    /// <summary>
    /// Update the visual affordability state. Unaffordable rows are grayed out at 0.5 alpha
    /// and marked non-interactable to prevent accidental clicks.
    /// </summary>
    private void UpdateAffordability(double currentGold)
    {
        int owned = GeneratorManager.Instance.GetOwnedCount(_generatorIndex);
        bool canAfford = currentGold >= _data.GetCost(owned);
        canvasGroup.alpha = canAfford ? 1f : 0.5f;
        canvasGroup.interactable = canAfford;
        canvasGroup.blocksRaycasts = true; // always visible to layout
    }

    /// <summary>
    /// Handle click/tap on the generator row. Delegates to GeneratorManager.TryPurchase.
    /// UI updates happen automatically via OnGoldChanged and OnGeneratorPurchased events.
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        GeneratorManager.Instance.TryPurchase(_generatorIndex);
    }
}
