using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image fill;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Vector2 screenOffset = new Vector2(0, 50); // Offset from top of screen

    private float maxFillAmount;
    private RectTransform rectTransform;

    private void Start()
    {
        // Auto-find PlayerHealth if not assigned
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogError("HealthBar: PlayerHealth reference not found!");
            return;
        }

        // Auto-find Canvas if not assigned
        if (canvas == null)
        {
            canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                // If this health bar isn't already under the canvas, parent it
                if (transform.parent != canvas.transform)
                {
                    transform.SetParent(canvas.transform, false);
                    Debug.Log("HealthBar: Parented to Canvas");
                }
            }
        }

        // Get the fill image if not assigned
        if (fill == null)
        {
            fill = GetComponentInChildren<Image>();
            if (fill == null)
            {
                Debug.LogError("HealthBar: Image component for fill not found!");
                return;
            }
        }

        // Get RectTransform for positioning
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("HealthBar: RectTransform not found!");
            return;
        }

        // Setup as UI element anchored to top-center of screen
        rectTransform.anchorMin = new Vector2(0.5f, 1f); // Top center
        rectTransform.anchorMax = new Vector2(0.5f, 1f);
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.anchoredPosition = new Vector2(screenOffset.x, -screenOffset.y);

        // Store the initial fill amount for scaling
        maxFillAmount = fill.fillAmount;

        // Subscribe to health changes
        playerHealth.OnHealthChanged += UpdateHealthBar;
        UpdateHealthBar(playerHealth.currentHealth, playerHealth.MaxHealth);

        Debug.Log("HealthBar: Setup complete. Anchored to camera screen position");
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (fill != null && maxHealth > 0)
        {
            float healthPercent = currentHealth / maxHealth;
            fill.fillAmount = healthPercent;

            // Optional: Change color based on health
            if (healthPercent > 0.5f)
                fill.color = Color.green;
            else if (healthPercent > 0.25f)
                fill.color = Color.yellow;
            else
                fill.color = Color.red;

            Debug.Log($"HealthBar: Updated to {healthPercent * 100}% ({currentHealth}/{maxHealth})");
        }
    }

    /// <summary>
    /// Allows adjusting the screen position of the health bar at runtime
    /// </summary>
    public void SetScreenOffset(Vector2 newOffset)
    {
        screenOffset = newOffset;
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(screenOffset.x, -screenOffset.y);
        }
    }
}
