using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the current wave number on screen during gameplay.
/// Auto-configures itself on a Canvas.
/// </summary>
public class WaveCounter : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Text waveText;
    [SerializeField] private Vector2 screenOffset = new Vector2(0, -50); // Offset from top-right

    private void Start()
    {
        // Auto-find GameManager if not assigned
        if (gameManager == null)
        {
            gameManager = GameManager.instance;
            if (gameManager == null)
            {
                Debug.LogError("WaveCounter: GameManager not found!");
                return;
            }
        }

        // Auto-find or create Text component
        if (waveText == null)
        {
            waveText = GetComponent<Text>();
            if (waveText == null)
            {
                Debug.LogError("WaveCounter: Text component not found!");
                return;
            }
        }

        // Setup RectTransform for positioning on screen
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            rectTransform = gameObject.AddComponent<RectTransform>();
        }

        // Position at top-right of screen
        rectTransform.anchorMin = new Vector2(1f, 1f); // Top-right anchor
        rectTransform.anchorMax = new Vector2(1f, 1f);
        rectTransform.pivot = new Vector2(1f, 1f);
        rectTransform.sizeDelta = new Vector2(300, 80);
        rectTransform.anchoredPosition = new Vector2(screenOffset.x - 20, screenOffset.y); // Offset from top-right

        // Setup Text styling
        waveText.fontSize = 40;
        waveText.fontStyle = FontStyle.Bold;
        waveText.alignment = TextAnchor.UpperRight;
        waveText.color = Color.white;

        // Update display on start
        UpdateWaveDisplay();

        // Subscribe to state changes
        if (gameManager != null)
        {
            gameManager.OnStateChanged += HandleStateChanged;
        }

        Debug.Log("WaveCounter: Setup complete");
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged -= HandleStateChanged;
        }
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        // Update wave display when state changes (especially when entering Playing state)
        if (state == GameManager.GameState.Playing)
        {
            UpdateWaveDisplay();
        }
    }

    private void UpdateWaveDisplay()
    {
        if (gameManager != null && waveText != null)
        {
            int currentWave = gameManager.GetCurrentWave();
            waveText.text = $"WAVE {currentWave}";
            Debug.Log($"WaveCounter: Updated display to Wave {currentWave}");
        }
    }

    /// <summary>
    /// Allows runtime adjustment of the screen position
    /// </summary>
    public void SetScreenOffset(Vector2 newOffset)
    {
        screenOffset = newOffset;
        RectTransform rect = GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchoredPosition = new Vector2(screenOffset.x - 20, screenOffset.y);
        }
    }
}
