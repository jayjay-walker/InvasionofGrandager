using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Helper script to set up the Wave Counter UI on a Canvas.
/// Attach this to an empty GameObject and it will create the wave counter display.
/// </summary>
public class WaveCounterSetup : MonoBehaviour
{
    [SerializeField] private bool setupOnStart = true;

    private void Start()
    {
        if (setupOnStart)
        {
            SetupWaveCounter();
        }
    }

    /// <summary>
    /// Creates or configures the wave counter on a Canvas.
    /// </summary>
    public static void SetupWaveCounter()
    {
        Debug.Log("WaveCounterSetup: Starting wave counter setup...");

        // Step 1: Find or create Canvas
        Canvas canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.Log("WaveCounterSetup: No Canvas found. Creating new Canvas...");
            GameObject canvasGO = new GameObject("GameplayCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvasGO.AddComponent<GraphicRaycaster>();

            Debug.Log("WaveCounterSetup: Canvas created successfully");
        }
        else
        {
            Debug.Log($"WaveCounterSetup: Found existing Canvas: {canvas.gameObject.name}");
        }

        // Step 2: Create Wave Counter GameObject
        Transform waveCounterTransform = canvas.transform.Find("WaveCounter");
        GameObject waveCounterGO;

        if (waveCounterTransform == null)
        {
            waveCounterGO = new GameObject("WaveCounter");
            waveCounterGO.transform.SetParent(canvas.transform, false);
            Debug.Log("WaveCounterSetup: Created Wave Counter GameObject");
        }
        else
        {
            waveCounterGO = waveCounterTransform.gameObject;
            Debug.Log("WaveCounterSetup: Found existing Wave Counter GameObject");
        }

        // Step 3: Setup RectTransform
        RectTransform waveCounterRect = waveCounterGO.GetComponent<RectTransform>();
        if (waveCounterRect == null)
            waveCounterRect = waveCounterGO.AddComponent<RectTransform>();

        // Position at top-right of screen
        waveCounterRect.anchorMin = new Vector2(1f, 1f);
        waveCounterRect.anchorMax = new Vector2(1f, 1f);
        waveCounterRect.pivot = new Vector2(1f, 1f);
        waveCounterRect.sizeDelta = new Vector2(300, 80);
        waveCounterRect.anchoredPosition = new Vector2(-20, -50);

        // Step 4: Create Text
        Transform textTransform = waveCounterGO.transform.Find("Text");
        GameObject textGO;

        if (textTransform == null)
        {
            textGO = new GameObject("Text");
            textGO.transform.SetParent(waveCounterGO.transform, false);
            Debug.Log("WaveCounterSetup: Created Text GameObject");
        }
        else
        {
            textGO = textTransform.gameObject;
        }

        RectTransform textRect = textGO.GetComponent<RectTransform>();
        if (textRect == null)
            textRect = textGO.AddComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Step 5: Setup Text Component
        Text textComponent = textGO.GetComponent<Text>();
        if (textComponent == null)
            textComponent = textGO.AddComponent<Text>();

        textComponent.text = "WAVE 1";
        textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        textComponent.fontSize = 40;
        textComponent.fontStyle = FontStyle.Bold;
        textComponent.alignment = TextAnchor.UpperRight;
        textComponent.color = Color.white;

        Debug.Log("WaveCounterSetup: Text configured");

        // Step 6: Add WaveCounter script
        WaveCounter waveCounterScript = waveCounterGO.GetComponent<WaveCounter>();
        if (waveCounterScript == null)
        {
            waveCounterScript = waveCounterGO.AddComponent<WaveCounter>();
            Debug.Log("WaveCounterSetup: WaveCounter script added");
        }

        Debug.Log("WaveCounterSetup: Wave Counter setup complete!");
    }
}
