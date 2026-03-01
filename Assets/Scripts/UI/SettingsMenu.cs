using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings panel accessed via a gear icon button on the HUD.
/// Provides manual save/load buttons and a confirmation dialog before loading.
/// Single save slot per user decision. UI layout is handled in the scene.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject confirmDialog;

    [Header("Buttons")]
    [SerializeField] private Button gearButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button confirmLoadButton;
    [SerializeField] private Button cancelLoadButton;

    private void Start()
    {
        settingsPanel.SetActive(false);
        confirmDialog.SetActive(false);

        gearButton.onClick.AddListener(OpenSettings);
        closeButton.onClick.AddListener(CloseSettings);
        saveButton.onClick.AddListener(OnSaveClicked);
        loadButton.onClick.AddListener(OnLoadClicked);
        confirmLoadButton.onClick.AddListener(OnConfirmLoad);
        cancelLoadButton.onClick.AddListener(OnCancelLoad);
    }

    /// <summary>
    /// Opens the settings panel and refreshes the load button interactability.
    /// </summary>
    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        loadButton.interactable = SaveManager.Instance.HasSaveFile();
    }

    /// <summary>
    /// Closes the settings panel and hides any open confirmation dialog.
    /// </summary>
    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        confirmDialog.SetActive(false);
    }

    /// <summary>
    /// Manual save: saves immediately, then closes the settings panel.
    /// </summary>
    private void OnSaveClicked()
    {
        SaveManager.Instance.Save();
        CloseSettings();
    }

    /// <summary>
    /// Shows the confirmation dialog: "Load save? Current progress will be replaced."
    /// The confirmation text is set on the dialog's TMP text element in the scene, not in code.
    /// </summary>
    private void OnLoadClicked()
    {
        confirmDialog.SetActive(true);
    }

    /// <summary>
    /// Confirmed load: loads the save file, hides the dialog, and closes settings.
    /// </summary>
    private void OnConfirmLoad()
    {
        SaveManager.Instance.Load();
        confirmDialog.SetActive(false);
        CloseSettings();
    }

    /// <summary>
    /// Cancel load: hides the confirmation dialog without loading.
    /// </summary>
    private void OnCancelLoad()
    {
        confirmDialog.SetActive(false);
    }
}
