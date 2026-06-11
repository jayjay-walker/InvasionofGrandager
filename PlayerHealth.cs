using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    private float health = 0f;

    [SerializeField]
    public float maxHealth = 100f;

    public float currentHealth => health;
    public float MaxHealth => maxHealth;

    public Action<float, float> OnHealthChanged;

    // Added for flashing red
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        health = maxHealth;
        Debug.Log("Player starting health: " + health);

        // Get the player's sprite renderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        OnHealthChanged?.Invoke(health, maxHealth);
    }

    public void UpdateHealth(float mod)
    {
        health += mod;

        Debug.Log("Player health updated: " + health);

        // Flash red ONLY when taking damage
        if (mod < 0)
            StartCoroutine(FlashRed());

        if (health > maxHealth)
        {
            health = maxHealth;
        }
        else if (health <= 0f)
        {
            health = 0f;
            Debug.Log("Player is dead");

            // Load the Main Menu scene on death
            SceneManager.LoadScene("MainMenu");
        }

        OnHealthChanged?.Invoke(health, maxHealth);
    }

    /// <summary>
    /// Restore health from save data
    /// </summary>
    public void RestoreHealth(float restoredHealth, float restoredMaxHealth)
    {
        maxHealth = restoredMaxHealth;
        health = restoredHealth;
        Debug.Log($"PlayerHealth: Restored to {health}/{maxHealth}");
        OnHealthChanged?.Invoke(health, maxHealth);
    }

    private IEnumerator FlashRed()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
        }
    }
}


