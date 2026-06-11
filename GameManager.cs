using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private int currentLevel = 0;
    public GameState currentState { get; private set; }

    private EnemySpawner spawner;
    private PauseManager pauseManager;

    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        spawner = FindFirstObjectByType<EnemySpawner>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        ChangeState(GameState.Playing);
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && currentState == GameState.Playing)
        {
            ChangeState(GameState.CardSelection);
            currentLevel++;
        }
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    public int GetCurrentWave()
    {
        return currentLevel + 1; // Wave counter starts at 1, level starts at 0
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;
        OnStateChanged?.Invoke(newState);
        HandleStateChanged();
    }

    private void HandleStateChanged()
    {
        Debug.Log($"GameManager: HandleStateChanged() - New state: {currentState}");

        switch (currentState)
        {
            case GameState.Playing:
                Debug.Log("GameManager: Entering Playing state");
                Time.timeScale = 1f;

                if (CardManager.Instance != null)
                    CardManager.Instance.HideCardSelection();
                else
                    Debug.LogError("GameManager: CardManager.Instance is NULL!");

                if (pauseManager != null)
                {
                    Debug.Log("GameManager: Calling pauseManager.HidePauseMenu()");
                    pauseManager.HidePauseMenu();
                }
                else
                {
                    Debug.LogError("GameManager: pauseManager is NULL!");
                }

                // Start next wave when returning to playing
                if (spawner != null)
                    spawner.StartCoroutine("SpawnWave");
                else
                    Debug.LogWarning("GameManager: Spawner is null, cannot start wave");
                break;

            case GameState.CardSelection:
                Debug.Log("GameManager: Entering CardSelection state");
                Time.timeScale = 0f;

                // Hide pause menu if it's showing
                if (pauseManager != null)
                {
                    pauseManager.HidePauseMenu();
                }

                if (CardManager.Instance != null)
                {
                    CardManager.Instance.HideCardSelection(); // Hide first to ensure clean state
                    // CardManager will show it after randomizing cards with delay
                }
                else
                    Debug.LogError("GameManager: CardManager.Instance is NULL!");
                break;

            case GameState.Paused:
                Debug.Log("GameManager: Entering Paused state");
                Time.timeScale = 0f;
                if (pauseManager != null)
                {
                    Debug.Log("GameManager: Calling pauseManager.ShowPauseMenu()");
                    pauseManager.ShowPauseMenu();
                }
                else
                {
                    Debug.LogError("GameManager: pauseManager is NULL!");
                }
                break;
        }
    }

    // CALLED BY ENEMYSPAWNER WHEN A WAVE ENDS
    public void OnWaveCompleted()
    {
        ChangeState(GameState.CardSelection);
        Debug.Log("Wave completed! Transitioning to card selection.");
    }

    /// <summary>
    /// Set the current level (used when loading)
    /// </summary>
    public void SetLevel(int level)
    {
        currentLevel = level;
        Debug.Log($"GameManager: Level set to {currentLevel}");
    }

    /// <summary>
    /// Save the game
    /// </summary>
    public void SaveGame(string slotName = "SaveSlot_1")
    {
        if (GameSaveManager.Instance != null)
        {
            bool success = GameSaveManager.Instance.SaveGame(slotName);
            if (success)
                Debug.Log($"GameManager: Game saved to slot {slotName}");
            else
                Debug.LogError($"GameManager: Failed to save game to slot {slotName}");
        }
        else
        {
            Debug.LogError("GameManager: GameSaveManager not found!");
        }
    }

    /// <summary>
    /// Load the game
    /// </summary>
    public void LoadGame(string slotName = "SaveSlot_1")
    {
        if (GameSaveManager.Instance != null)
        {
            bool success = GameSaveManager.Instance.LoadGame(slotName);
            if (success)
            {
                Debug.Log($"GameManager: Game loaded from slot {slotName}");
                // Resume game after loading
                ChangeState(GameState.Playing);
            }
            else
                Debug.LogError($"GameManager: Failed to load game from slot {slotName}");
        }
        else
        {
            Debug.LogError("GameManager: GameSaveManager not found!");
        }
    }

    public enum GameState
    {
        Playing,
        CardSelection,
        Paused
    }
}


