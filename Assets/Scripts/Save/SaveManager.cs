using UnityEngine;
using System.IO;
using System.Collections;

/// <summary>
/// Singleton manager for all persistence: save, load, auto-save, and save-on-exit.
/// Uses atomic writes (temp file + rename) to prevent save corruption.
/// Persists across scene loads via DontDestroyOnLoad.
/// </summary>
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string SAVE_FILE_NAME = "save.json";
    private const float AUTO_SAVE_INTERVAL = 30f;

    [SerializeField] private SaveIndicator saveIndicator;

    private string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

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

    private void Start()
    {
        Load(); // attempt to load on startup (silently fails if no save)
        StartCoroutine(AutoSaveLoop());
    }

    /// <summary>
    /// Gathers all game state, serializes to JSON, and writes atomically to disk.
    /// Shows the save indicator on success.
    /// </summary>
    public void Save()
    {
        SaveData data = new SaveData
        {
            gold = GameManager.Instance.Gold,
            goldPerClick = GameManager.Instance.GoldPerClick,
            generatorCounts = GeneratorManager.Instance.GetOwnedCounts(),
            lastSaveTimestamp = System.DateTime.UtcNow.ToString("o"),

            // Phase 3 placeholders -- defaults
            prestigeCurrency = 0,
            prestigeMultiplier = 1.0,
            totalPrestiges = 0
        };

        string json = JsonUtility.ToJson(data, true);
        AtomicWriteText(SavePath, json);
        Debug.Log($"Game saved to {SavePath}");
        saveIndicator?.Show();
    }

    /// <summary>
    /// Reads JSON save file and restores all game state.
    /// Returns true on success, false if no save file or on error.
    /// </summary>
    public bool Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("No save file found at " + SavePath);
            return false;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            GameManager.Instance.SetGold(data.gold);
            GameManager.Instance.GoldPerClick = data.goldPerClick;
            GeneratorManager.Instance.SetOwnedCounts(data.generatorCounts);

            Debug.Log("Game loaded successfully");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Load failed: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Returns true if a save file exists on disk.
    /// Used by SettingsMenu to enable/disable the Load button.
    /// </summary>
    public bool HasSaveFile()
    {
        return File.Exists(SavePath);
    }

    /// <summary>
    /// Writes text to a file atomically using a temp file + rename pattern.
    /// If the write fails mid-way, the original file remains intact.
    /// </summary>
    private static void AtomicWriteText(string path, string content)
    {
        string tempPath = path + ".tmp";

        try
        {
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(tempPath, content);

            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Save failed: {e.Message}");

            // Clean up temp file if it was created
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    /// <summary>
    /// Auto-save coroutine that fires every AUTO_SAVE_INTERVAL seconds.
    /// Uses WaitForSecondsRealtime so auto-save works even if Time.timeScale is 0.
    /// </summary>
    private IEnumerator AutoSaveLoop()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(AUTO_SAVE_INTERVAL);
            Save();
        }
    }

    /// <summary>
    /// Save when the application is backgrounded (mobile).
    /// </summary>
    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            Save();
        }
    }

    /// <summary>
    /// Save when the application is quitting.
    /// </summary>
    private void OnApplicationQuit()
    {
        Save();
    }
}
