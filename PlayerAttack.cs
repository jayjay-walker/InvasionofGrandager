using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 0.25f;
    [SerializeField] private float attackRange = 0.35f;
    [SerializeField] private int damage = 1;

    [Header("References")]
    [SerializeField] private Transform attackPoint;   // EMPTY transform (parent of SlashEffect)
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private Animator animator;       // Animator on SlashEffect

    private float nextAttackTime = 0f;
    private Camera cam;

    // Current stats from PlayerStats
    private float currentDamage;
    private float currentCooldown;
    private float currentAttackRange;

    private void Start()
    {
        cam = Camera.main;
        if (cam == null)
            Debug.LogError("PlayerCombat: Main Camera not found!");

        // Initialize current stats
        if (PlayerStats.Instance != null)
        {
            currentDamage = (int)PlayerStats.Instance.GetAttackDamage();
            currentCooldown = PlayerStats.Instance.GetAttackCooldown();
            currentAttackRange = PlayerStats.Instance.GetAttackRange();

            // Listen to stat changes from cards
            PlayerStats.Instance.OnAttackDamageChanged += OnDamageChanged;
            PlayerStats.Instance.OnAttackCooldownChanged += OnCooldownChanged;
            PlayerStats.Instance.OnAttackRangeChanged += OnRangeChanged;
        }
        else
        {
            Debug.LogWarning("PlayerCombat: PlayerStats not found!");
            currentDamage = damage;
            currentCooldown = attackCooldown;
            currentAttackRange = attackRange;
        }

        if (attackPoint == null)
            Debug.LogError("PlayerCombat: attackPoint is not assigned!");

        if (animator == null)
            Debug.LogError("PlayerCombat: animator is not assigned!");
    }

    private void OnDestroy()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.OnAttackDamageChanged -= OnDamageChanged;
            PlayerStats.Instance.OnAttackCooldownChanged -= OnCooldownChanged;
            PlayerStats.Instance.OnAttackRangeChanged -= OnRangeChanged;
        }
    }

    private void OnDamageChanged(float newDamage)
    {
        currentDamage = newDamage;
        Debug.Log($"PlayerCombat: Damage updated to {currentDamage}");
    }

    private void OnCooldownChanged(float newCooldown)
    {
        currentCooldown = newCooldown;
        Debug.Log($"PlayerCombat: Attack cooldown updated to {currentCooldown}");
    }

    private void OnRangeChanged(float newRange)
    {
        currentAttackRange = newRange;
        Debug.Log($"PlayerCombat: Attack range updated to {currentAttackRange}");
    }

    private void Update()
    {
        // Only allow attacks when game is in Playing state
        if (GameManager.instance.currentState == GameManager.GameState.Playing)
        {
            // Rotate attack point toward mouse (omnidirectional)
            RotateAttackPointTowardMouse();

            // Check for attack input
            if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + currentCooldown;
            }
        }
    }

    private void RotateAttackPointTowardMouse()
    {
        if (cam == null || attackPoint == null)
            return;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos = cam.ScreenToWorldPoint(mousePos);

        Vector2 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate attack point to face mouse (360 degrees)
        attackPoint.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void Attack()
    {
        // Check if attackPoint is assigned
        if (attackPoint == null)
        {
            Debug.LogError("PlayerCombat: attackPoint is NULL!");
            return;
        }

        if (animator != null)
            animator.SetTrigger("Slash");

        // Raycast to detect enemies
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            currentAttackRange,
            enemyLayers
        );

        Debug.Log($"PlayerCombat: Attack! Found {hitEnemies.Length} colliders in range {currentAttackRange}");

        foreach (Collider2D enemy in hitEnemies)
        {
            // Ignore trigger colliders (detection only)
            if (enemy.isTrigger)
                continue;

            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                Debug.Log($"PlayerCombat: Dealing {(int)currentDamage} damage to {enemy.gameObject.name}");
                health.TakeDamage((int)currentDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}


