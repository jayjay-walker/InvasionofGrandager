using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Helper script to set up the Health Bar on a Canvas during runtime.
/// Can be attached to an empty GameObject or called via code.
/// </summary>
public class HealthBarCanvasSetup : MonoBehaviour
{
    [SerializeField] private bool setupOnStart = true;

    private void Start()
    {
        if (setupOnStart)
        {
            SetupHealthBarUI();
        }
    }

    /// <summary>
    /// Creates or finds a Canvas and sets up the Health Bar UI on it.
    /// </summary>
    public static void SetupHealthBarUI()
    {
        Debug.Log("HealthBarCanvasSetup: Starting health bar UI setup...");

        // Step 1: Find or create Canvas
        Canvas canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.Log("HealthBarCanvasSetup: No Canvas found. Creating new Canvas...");
            GameObject canvasGO = new GameObject("GameplayCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            // Add CanvasScaler for proper UI scaling
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Add GraphicRaycaster for UI interactions
            canvasGO.AddComponent<GraphicRaycaster>();

            Debug.Log("HealthBarCanvasSetup: Canvas created successfully");
        }
        else
        {
            Debug.Log($"HealthBarCanvasSetup: Found existing Canvas: {canvas.gameObject.name}");
        }

        // Step 2: Create Health Bar Background
        Transform healthBarTransform = canvas.transform.Find("HealthBar");
        GameObject healthBarGO;

        if (healthBarTransform == null)
        {
            healthBarGO = new GameObject("HealthBar");
            healthBarGO.transform.SetParent(canvas.transform, false);
            Debug.Log("HealthBarCanvasSetup: Created Health Bar GameObject");
        }
        else
        {
            healthBarGO = healthBarTransform.gameObject;
            Debug.Log("HealthBarCanvasSetup: Found existing Health Bar GameObject");
        }

        // Setup Health Bar RectTransform
        RectTransform healthBarRect = healthBarGO.GetComponent<RectTransform>();
        if (healthBarRect == null)
            healthBarRect = healthBarGO.AddComponent<RectTransform>();

        // Position at top-center of screen
        healthBarRect.anchorMin = new Vector2(0.5f, 1f);
        healthBarRect.anchorMax = new Vector2(0.5f, 1f);
        healthBarRect.pivot = new Vector2(0.5f, 1f);
        healthBarRect.sizeDelta = new Vector2(400, 50);
        healthBarRect.anchoredPosition = new Vector2(0, -30);

        // Add Image component for background
        Image healthBarBG = healthBarGO.GetComponent<Image>();
        if (healthBarBG == null)
            healthBarBG = healthBarGO.AddComponent<Image>();
        healthBarBG.color = new Color(0.2f, 0.2f, 0.2f, 0.8f); // Dark semi-transparent background
        Debug.Log("HealthBarCanvasSetup: Health Bar background configured");

        // Step 3: Create Health Bar Fill
        Transform fillTransform = healthBarGO.transform.Find("Fill");
        GameObject fillGO;

        if (fillTransform == null)
        {
            fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(healthBarGO.transform, false);
            Debug.Log("HealthBarCanvasSetup: Created Fill GameObject");
        }
        else
        {
            fillGO = fillTransform.gameObject;
            Debug.Log("HealthBarCanvasSetup: Found existing Fill GameObject");
        }

        // Setup Fill RectTransform
        RectTransform fillRect = fillGO.GetComponent<RectTransform>();
        if (fillRect == null)
            fillRect = fillGO.AddComponent<RectTransform>();

        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        // Add Image component for fill
        Image fillImage = fillGO.GetComponent<Image>();
        if (fillImage == null)
            fillImage = fillGO.AddComponent<Image>();
        fillImage.color = Color.green;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillAmount = 1f;
        Debug.Log("HealthBarCanvasSetup: Fill image configured");

        // Step 4: Add HealthBar script if not present
        HealthBar healthBarScript = healthBarGO.GetComponent<HealthBar>();
        if (healthBarScript == null)
        {
            healthBarScript = healthBarGO.AddComponent<HealthBar>();
            Debug.Log("HealthBarCanvasSetup: HealthBar script added");
        }

        Debug.Log("HealthBarCanvasSetup: Health Bar UI setup complete!");
    }
}
