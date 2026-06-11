using UnityEngine;
using System.IO;

/// <summary>
/// Manages saving and loading game state.
/// Handles JSON serialization and file I/O for save slots.
/// </summary>
public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance { get; private set; }

    private string saveFolderPath;
    private const string SAVE_FOLDER = "SaveData";
    private const string SAVE_FILE_EXTENSION = ".json";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Create save folder if it doesn't exist
        saveFolderPath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
        if (!Directory.Exists(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
            Debug.Log($"GameSaveManager: Created save folder at {saveFolderPath}");
        }
    }

    /// <summary>
    /// Save the current game state to a slot
    /// </summary>
    public bool SaveGame(string slotName = "SaveSlot_1")
    {
        try
        {
            GameSaveData saveData = new GameSaveData();
            saveData.saveName = slotName;

            // Collect player stats
            if (PlayerStats.Instance != null)
            {
                saveData.playerStats.moveSpeedMultiplier = GetPrivateField<float>(PlayerStats.Instance, "moveSpeedMultiplier");
                saveData.playerStats.attackDamageBonus = GetPrivateField<float>(PlayerStats.Instance, "attackDamageBonus");
                saveData.playerStats.attackCooldownMultiplier = GetPrivateField<float>(PlayerStats.Instance, "attackCooldownMultiplier");
                saveData.playerStats.attackRangeMultiplier = GetPrivateField<float>(PlayerStats.Instance, "attackRangeMultiplier");
            }

            // Collect player health
            if (PlayerHealth.Instance != null)
            {
                saveData.playerStats.currentHealth = PlayerHealth.Instance.currentHealth;
                saveData.playerStats.maxHealth = PlayerHealth.Instance.MaxHealth;
            }

            // Collect game state
            if (GameManager.instance != null)
            {
                saveData.gameState.currentLevel = GameManager.instance.GetCurrentLevel();
                saveData.gameState.playerPositionX = GameManager.instance.GetComponentInParent<Transform>().position.x;
                saveData.gameState.playerPositionY = GameManager.instance.GetComponentInParent<Transform>().position.y;
            }

            // Serialize to JSON
            string json = JsonUtility.ToJson(saveData, true);

            // Save to file
            string filePath = Path.Combine(saveFolderPath, slotName + SAVE_FILE_EXTENSION);
            File.WriteAllText(filePath, json);

            Debug.Log($"GameSaveManager: Game saved to {filePath}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GameSaveManager: Error saving game - {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Load game state from a save slot
    /// </summary>
    public bool LoadGame(string slotName = "SaveSlot_1")
    {
        try
        {
            string filePath = Path.Combine(saveFolderPath, slotName + SAVE_FILE_EXTENSION);

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"GameSaveManager: Save file not found at {filePath}");
                return false;
            }

            // Read and deserialize JSON
            string json = File.ReadAllText(filePath);
            GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);

            // Restore player stats
            if (PlayerStats.Instance != null)
            {
                SetPrivateField(PlayerStats.Instance, "moveSpeedMultiplier", saveData.playerStats.moveSpeedMultiplier);
                SetPrivateField(PlayerStats.Instance, "attackDamageBonus", saveData.playerStats.attackDamageBonus);
                SetPrivateField(PlayerStats.Instance, "attackCooldownMultiplier", saveData.playerStats.attackCooldownMultiplier);
                SetPrivateField(PlayerStats.Instance, "attackRangeMultiplier", saveData.playerStats.attackRangeMultiplier);

                // Trigger stat change events
                PlayerStats.Instance.TriggerStatUpdates();
            }

            // Restore player health
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.RestoreHealth(saveData.playerStats.currentHealth, saveData.playerStats.maxHealth);
            }

            // Restore game state
            if (GameManager.instance != null)
            {
                GameManager.instance.SetLevel(saveData.gameState.currentLevel);
            }

            Debug.Log($"GameSaveManager: Game loaded from {filePath}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GameSaveManager: Error loading game - {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Check if a save slot exists
    /// </summary>
    public bool SaveSlotExists(string slotName)
    {
        string filePath = Path.Combine(saveFolderPath, slotName + SAVE_FILE_EXTENSION);
        return File.Exists(filePath);
    }

    /// <summary>
    /// Delete a save slot
    /// </summary>
    public bool DeleteSaveSlot(string slotName)
    {
        try
        {
            string filePath = Path.Combine(saveFolderPath, slotName + SAVE_FILE_EXTENSION);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log($"GameSaveManager: Deleted save slot {slotName}");
                return true;
            }
            return false;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GameSaveManager: Error deleting save slot - {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get save file info
    /// </summary>
    public GameSaveData GetSaveInfo(string slotName)
    {
        try
        {
            string filePath = Path.Combine(saveFolderPath, slotName + SAVE_FILE_EXTENSION);
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                return JsonUtility.FromJson<GameSaveData>(json);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GameSaveManager: Error reading save info - {e.Message}");
        }
        return null;
    }

    // Helper methods for reflection (accessing private fields)
    private T GetPrivateField<T>(object obj, string fieldName)
    {
        var field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        return field != null ? (T)field.GetValue(obj) : default(T);
    }

    private void SetPrivateField<T>(object obj, string fieldName, T value)
    {
        var field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        if (field != null)
            field.SetValue(obj, value);
    }
}
