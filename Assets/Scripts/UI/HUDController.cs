using UnityEngine;
using TMPro;

/// <summary>
/// HUD displaying gold total and gold/sec.
/// Gold total updates reactively via GameEvents.OnGoldChanged.
/// Gold/sec updates each frame (acceptable since it changes rarely).
/// </summary>
public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI goldPerSecText;

    private void Start()
    {
        // Initialize display so HUD shows correct values before first click
        UpdateGoldDisplay(GameManager.Instance.Gold);
    }

    private void OnEnable()
    {
        GameEvents.OnGoldChanged += UpdateGoldDisplay;
    }

    private void OnDisable()
    {
        GameEvents.OnGoldChanged -= UpdateGoldDisplay;
    }

    private void UpdateGoldDisplay(double gold)
    {
        goldText.text = NumberFormatter.Format(gold);
    }

    private void Update()
    {
        goldPerSecText.text = NumberFormatter.Format(GameManager.Instance.GoldPerSecond) + "/s";
    }
}
