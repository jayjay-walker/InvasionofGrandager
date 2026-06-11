using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damage = 1f;
    public float damageInterval = 0.5f;

    private float nextDamageTime = 0f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            PlayerHealth player = collision.collider.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.UpdateHealth(-damage);
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }
}

