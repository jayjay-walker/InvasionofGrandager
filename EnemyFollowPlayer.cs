using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;        // Reference to the player
    public float speed = 3f;        // Movement speed
    public float stopDistance = 1.5f; // Distance to stop from player

    void Update()
    {
        if (player != null)
        {
            // Calculate distance to player
            float distance = Vector2.Distance(transform.position, player.position);

            // Only move if further than stopDistance
            if (distance > stopDistance)
            {
                // Move enemy toward player
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    player.position,
                    speed * Time.deltaTime
                );

                // Make enemy face the player
                Vector2 direction = player.position - transform.position;
                if (direction.x > 0)
                    transform.localScale = new Vector3(1, 1, 1);
                else if (direction.x < 0)
                    transform.localScale = new Vector3(-1, 1, 1);
            }
        }
    }
}