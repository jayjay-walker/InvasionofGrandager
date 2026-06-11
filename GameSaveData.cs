using UnityEngine;
using System;

/// <summary>
/// Data structure that holds all game state information for saving/loading.
/// This is serialized to JSON and saved to disk.
/// </summary>
[System.Serializable]
public class GameSaveData
{
    [System.Serializable]
    public class PlayerStatsData
    {
        public float moveSpeedMultiplier;
        public float attackDamageBonus;
        public float attackCooldownMultiplier;
        public float attackRangeMultiplier;
        public float currentHealth;
        public float maxHealth;
    }

    [System.Serializable]
    public class GameStateData
    {
        public int currentLevel;
        public float playerPositionX;
        public float playerPositionY;
        public int selectedCardsCount;
    }

    public PlayerStatsData playerStats = new PlayerStatsData();
    public GameStateData gameState = new GameStateData();
    public long saveTimestamp;
    public string saveName = "SaveSlot_1";

    public GameSaveData()
    {
        saveTimestamp = System.DateTime.Now.Ticks;
    }

    public string GetFormattedDate()
    {
        return System.DateTime.FromFileTime(saveTimestamp).ToString("yyyy-MM-dd HH:mm:ss");
    }
}
