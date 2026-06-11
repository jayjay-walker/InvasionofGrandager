using System;
using UnityEngine;

/// <summary>
/// Manages all player stat modifications from cards and other sources.
/// This is the central hub for applying card effects to player abilities.
/// </summary>
public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Base Stats")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseAttackDamage = 1f;
    [SerializeField] private float baseAttackCooldown = 0.25f;
    [SerializeField] private float baseAttackRange = 0.35f;

    // Current multipliers/bonuses
    private float moveSpeedMultiplier = 1f;
    private float attackDamageBonus = 0f;
    private float attackCooldownMultiplier = 1f;
    private float attackRangeMultiplier = 1f;

    // Events for UI and other systems to listen to
    public event Action<float> OnMoveSpeedChanged;
    public event Action<float> OnAttackDamageChanged;
    public event Action<float> OnAttackCooldownChanged;
    public event Action<float> OnAttackRangeChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Get the current effective move speed after all modifiers
    /// </summary>
    public float GetMoveSpeed()
    {
        return baseMoveSpeed * moveSpeedMultiplier;
    }

    /// <summary>
    /// Get the current effective attack damage after all modifiers
    /// </summary>
    public float GetAttackDamage()
    {
        return baseAttackDamage + attackDamageBonus;
    }

    /// <summary>
    /// Get the current effective attack cooldown after all modifiers
    /// </summary>
    public float GetAttackCooldown()
    {
        return baseAttackCooldown * attackCooldownMultiplier;
    }

    /// <summary>
    /// Get the current effective attack range after all modifiers
    /// </summary>
    public float GetAttackRange()
    {
        return baseAttackRange * attackRangeMultiplier;
    }

    /// <summary>
    /// Apply a card effect to player stats
    /// </summary>
    public void ApplyCardEffect(CardSO card)
    {
        if (card == null)
        {
            Debug.LogError("PlayerStats: Trying to apply null card effect!");
            return;
        }

        Debug.Log($"PlayerStats: Applying card effect - {card.cardText} ({card.effectType}: {card.effectValue})");

        switch (card.effectType)
        {
            case CardEffect.DamageIncrease:
                IncreaseDamage(card.effectValue);
                break;

            case CardEffect.HealthIncrease:
                IncreaseHealth(card.effectValue);
                break;

            case CardEffect.SpeedIncrease:
                IncreaseSpeed(card.effectValue);
                break;

            case CardEffect.AttackSpeedIncrease:
                IncreaseAttackSpeed(card.effectValue);
                break;

            case CardEffect.AreaIncrease:
                IncreaseAttackArea(card.effectValue);
                break;

            default:
                Debug.LogWarning($"PlayerStats: Unknown card effect type: {card.effectType}");
                break;
        }
    }

    /// <summary>
    /// Increase attack damage
    /// </summary>
    private void IncreaseDamage(float amount)
    {
        attackDamageBonus += amount;
        Debug.Log($"PlayerStats: Attack damage increased by {amount}. New damage: {GetAttackDamage()}");
        OnAttackDamageChanged?.Invoke(GetAttackDamage());
    }

    /// <summary>
    /// Increase max health
    /// </summary>
    private void IncreaseHealth(float amount)
    {
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.maxHealth += amount;
            // Heal the player by the amount added
            playerHealth.UpdateHealth(amount);
            Debug.Log($"PlayerStats: Max health increased by {amount}. New max health: {playerHealth.MaxHealth}");
        }
        else
        {
            Debug.LogError("PlayerStats: PlayerHealth component not found!");
        }
    }

    /// <summary>
    /// Increase movement speed
    /// </summary>
    private void IncreaseSpeed(float percent)
    {
        // Convert percent to multiplier (e.g., 25 = 1.25x speed)
        float multiplier = 1f + (percent / 100f);
        moveSpeedMultiplier *= multiplier;
        Debug.Log($"PlayerStats: Move speed increased by {percent}%. Multiplier: {moveSpeedMultiplier}. New speed: {GetMoveSpeed()}");
        OnMoveSpeedChanged?.Invoke(GetMoveSpeed());
    }

    /// <summary>
    /// Increase attack speed (decrease cooldown)
    /// </summary>
    private void IncreaseAttackSpeed(float percent)
    {
        // Decrease cooldown by percent (e.g., 25 = 25% faster = 0.75x cooldown)
        float multiplier = 1f - (percent / 100f);
        attackCooldownMultiplier *= Mathf.Max(0.1f, multiplier); // Minimum 10% of original cooldown
        Debug.Log($"PlayerStats: Attack speed increased by {percent}%. Cooldown multiplier: {attackCooldownMultiplier}. New cooldown: {GetAttackCooldown()}");
        OnAttackCooldownChanged?.Invoke(GetAttackCooldown());
    }

    /// <summary>
    /// Increase attack area/range
    /// </summary>
    private void IncreaseAttackArea(float percent)
    {
        // Convert percent to multiplier (e.g., 25 = 1.25x range)
        float multiplier = 1f + (percent / 100f);
        attackRangeMultiplier *= multiplier;
        Debug.Log($"PlayerStats: Attack range increased by {percent}%. Multiplier: {attackRangeMultiplier}. New range: {GetAttackRange()}");
        OnAttackRangeChanged?.Invoke(GetAttackRange());
    }

    /// <summary>
    /// Reset all stats to base values (for testing or new game)
    /// </summary>
    public void ResetStats()
    {
        moveSpeedMultiplier = 1f;
        attackDamageBonus = 0f;
        attackCooldownMultiplier = 1f;
        attackRangeMultiplier = 1f;

        OnMoveSpeedChanged?.Invoke(GetMoveSpeed());
        OnAttackDamageChanged?.Invoke(GetAttackDamage());
        OnAttackCooldownChanged?.Invoke(GetAttackCooldown());
        OnAttackRangeChanged?.Invoke(GetAttackRange());

        Debug.Log("PlayerStats: All stats reset to base values");
    }

    /// <summary>
    /// Trigger all stat update events (used after loading)
    /// </summary>
    public void TriggerStatUpdates()
    {
        OnMoveSpeedChanged?.Invoke(GetMoveSpeed());
        OnAttackDamageChanged?.Invoke(GetAttackDamage());
        OnAttackCooldownChanged?.Invoke(GetAttackCooldown());
        OnAttackRangeChanged?.Invoke(GetAttackRange());

        Debug.Log("PlayerStats: All stat update events triggered");
    }
}
