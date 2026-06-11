using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private float attackTimer = 0f;
    private Transform target;

    private void Update()
    {
        if (target != null)
        {
            // Move toward player
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );
        }

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            target = other.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            target = null;
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (attackTimer <= 0f)
            {
                PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();

                if (health != null)
                {
                    health.UpdateHealth(-attackDamage);
                }

                attackTimer = attackCooldown;
            }
        }
    }
}
