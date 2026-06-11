using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private string currentSaveSlot = "SaveSlot_1";

    private void Start()
    {
        Debug.Log("PauseManager: Start() called");

        if (gameManager == null)
        {
            gameManager = GameManager.instance;
            if (gameManager == null)
                Debug.LogError("PauseManager: Could not find GameManager!");
            else
                Debug.Log("PauseManager: GameManager found via static instance");
        }
        else
        {
            Debug.Log("PauseManager: GameManager was assigned in Inspector");
        }

        if (pauseMenu == null)
        {
            Debug.LogError("PauseManager: pauseMenu is NOT assigned! Please drag the pause menu panel into this field in the Inspector.");
        }
        else
        {
            pauseMenu.SetActive(false);
            Debug.Log("PauseManager: Pause menu found and set to inactive");
        }
    }

    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log($"P pressed! Current state: {gameManager.currentState}");

            // Can't pause during card selection
            if (gameManager.currentState == GameManager.GameState.CardSelection)
            {
                Debug.Log("Cannot pause during card selection.");
                return;
            }

            if (gameManager.currentState == GameManager.GameState.Playing)
            {
                Debug.Log("Transitioning from Playing to Paused");
                gameManager.ChangeState(GameManager.GameState.Paused);
            }
            else if (gameManager.currentState == GameManager.GameState.Paused)
            {
                Debug.Log("Transitioning from Paused to Playing");
                gameManager.ChangeState(GameManager.GameState.Playing);
            }
        }

        // Q button to unpause/resume from any state
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Debug.Log($"Q pressed! Current state: {gameManager.currentState}");

            // From Paused state, return to Playing
            if (gameManager.currentState == GameManager.GameState.Paused)
            {
                Debug.Log("Q pressed: Transitioning from Paused to Playing");
                gameManager.ChangeState(GameManager.GameState.Playing);
            }
            // From CardSelection state, advance to Playing
            else if (gameManager.currentState == GameManager.GameState.CardSelection)
            {
                Debug.Log("Q pressed: Skipping card selection, advancing to Playing");
                gameManager.ChangeState(GameManager.GameState.Playing);
            }
        }
    }

    public void ShowPauseMenu()
    {
        Debug.Log($"ShowPauseMenu() called. pauseMenu is null: {pauseMenu == null}");
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
            Debug.Log($"Pause menu activated. Is now active: {pauseMenu.activeSelf}");
        }
        else
        {
            Debug.LogError("PauseManager: ShowPauseMenu() called but pauseMenu is NULL! Assign it in the Inspector!");
        }
    }

    public void HidePauseMenu()
    {
        Debug.Log($"HidePauseMenu() called. pauseMenu is null: {pauseMenu == null}");
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
            Debug.Log($"Pause menu deactivated. Is now active: {pauseMenu.activeSelf}");
        }
    }

    public void ResumeGame()
    {
        gameManager.ChangeState(GameManager.GameState.Playing);
        Debug.Log("Game resumed via button.");
    }

    public void SaveGame()
    {
        Debug.Log($"PauseManager: SaveGame() called for slot {currentSaveSlot}");

        // Validate prerequisites
        if (gameManager == null)
        {
            Debug.LogError("PauseManager: Cannot save - GameManager is null!");
            return;
        }

        if (GameSaveManager.Instance == null)
        {
            Debug.LogError("PauseManager: Cannot save - GameSaveManager.Instance is null! Make sure GameSaveManager exists in the scene.");
            return;
        }

        if (PlayerHealth.Instance == null)
        {
            Debug.LogWarning("PauseManager: SaveGame() - PlayerHealth.Instance is null, save may be incomplete");
        }

        if (PlayerStats.Instance == null)
        {
            Debug.LogWarning("PauseManager: SaveGame() - PlayerStats.Instance is null, save may be incomplete");
        }

        // Call save
        try
        {
            gameManager.SaveGame(currentSaveSlot);
            Debug.Log($"PauseManager: Game saved successfully to slot {currentSaveSlot}!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"PauseManager: Error during SaveGame: {e.Message}\n{e.StackTrace}");
        }
    }

    public void LoadGame()
    {
        Debug.Log($"PauseManager: LoadGame() called for slot {currentSaveSlot}");

        if (gameManager == null)
        {
            Debug.LogError("PauseManager: Cannot load - GameManager is null!");
            return;
        }

        if (GameSaveManager.Instance == null)
        {
            Debug.LogError("PauseManager: Cannot load - GameSaveManager.Instance is null!");
            return;
        }

        // Check if save file exists
        if (!GameSaveManager.Instance.SaveSlotExists(currentSaveSlot))
        {
            Debug.LogWarning($"PauseManager: Save file for slot {currentSaveSlot} does not exist!");
            return;
        }

        try
        {
            gameManager.LoadGame(currentSaveSlot);
            Debug.Log($"PauseManager: Game loaded successfully from slot {currentSaveSlot}!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"PauseManager: Error during LoadGame: {e.Message}\n{e.StackTrace}");
        }
    }

    public void SetSaveSlot(string slotName)
    {
        currentSaveSlot = slotName;
        Debug.Log($"PauseManager: Save slot changed to {currentSaveSlot}");
    }

    public void QuitGame()
    {
        Debug.Log("PauseManager: Quitting application...");
        // Reset time scale before quitting
        Time.timeScale = 1f;
        // Save game before quitting
        SaveGame();
        // Quit the application
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void QuitToMainMenu()
    {
        Debug.Log("PauseManager: Quitting to main menu...");
        // Reset time scale before loading new scene
        Time.timeScale = 1f;
        // Save game before quitting to menu
        SaveGame();

        // Load main menu scene with error handling
        try
        {
            Debug.Log("PauseManager: Loading MainMenu scene...");
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            Debug.Log("PauseManager: MainMenu scene load initiated");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"PauseManager: Error loading MainMenu scene - {e.Message}");
            Debug.LogError("PauseManager: Make sure the MainMenu scene exists and is added to Build Settings");
        }
    }
}


