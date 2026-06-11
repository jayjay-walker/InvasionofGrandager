using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab")]
    [SerializeField] private GameObject hordePrefab;
    [SerializeField] private GameObject bossPrefab;

    [Header("Wave Settings")]
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private int enemiesPerWave = 3;

    [Header("Spawn Area")]
    [SerializeField] private float spawnRangeX = 100f;
    [SerializeField] private float spawnRangeY = 100f;

    [Header("Spacing")]
    [SerializeField] private float minEnemySpacing = 1.2f;

    [Header("Player Safety Zone")]
    [SerializeField] private float minDistanceFromPlayer = 4f; // Reduced from 8 to 4 for closer spawning

    public static int activeEnemies = 0;

    private int currentWave = 1;
    private bool waveInProgress = false;
    private Transform playerTransform;

    private List<Vector3> usedSpawnPositions = new List<Vector3>();

    void Start()
    {
        // Cache player reference for better performance
        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO != null)
        {
            playerTransform = playerGO.transform;
            Debug.Log("EnemySpawner: Player found at " + playerTransform.position);
        }
        else
        {
            Debug.LogError("EnemySpawner: Player with 'Player' tag not found!");
        }

        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            if (!waveInProgress)
            {
                yield return StartCoroutine(SpawnWave());
                yield return new WaitForSeconds(timeBetweenWaves);
            }

            yield return null;
        }
    }

    private IEnumerator SpawnWave()
    {
        waveInProgress = true;
        usedSpawnPositions.Clear();

        if (currentWave == 2)
        {
            SpawnBoss();
            while (activeEnemies > 0)
                yield return null;

            GameManager.instance.OnWaveCompleted();
            currentWave++;
            waveInProgress = false;
            yield break;
        }

        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.2f);
        }

        while (activeEnemies > 0)
            yield return null;

        GameManager.instance.OnWaveCompleted();

        currentWave++;
        enemiesPerWave += 2;

        waveInProgress = false;
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPos;
        int attempts = 0;
        const int maxAttempts = 50; // Increased from 20 to 50 for better placement

        do
        {
            // Spawn in a wider area around the spawner
            spawnPos = transform.position + new Vector3(
                Random.Range(-spawnRangeX, spawnRangeX),
                Random.Range(-spawnRangeY, spawnRangeY),
                0f
            );

            attempts++;

            if (attempts > maxAttempts)
            {
                Debug.LogWarning("EnemySpawner: Could not find valid spawn position after " + maxAttempts + " attempts");
                break;
            }

        } while (!IsPositionValid(spawnPos));

        usedSpawnPositions.Add(spawnPos);

        Instantiate(hordePrefab, spawnPos, Quaternion.identity);
        activeEnemies++;

        Debug.Log($"EnemySpawner: Enemy spawned at {spawnPos}, Distance from player: {Vector3.Distance(spawnPos, playerTransform.position)}");
    }

    public void OnWaveCompleted()
    {
        Debug.Log("Wave " + currentWave + " completed!");
    }

    private void SpawnBoss()
    {
        Debug.Log("Boss spawning...");

        Vector3 pos;
        int attempts = 0;
        const int maxAttempts = 30;

        // Spawn boss further away from player than regular enemies
        do
        {
            pos = transform.position + new Vector3(
                Random.Range(-spawnRangeX * 1.5f, spawnRangeX * 1.5f),
                Random.Range(-spawnRangeY * 1.5f, spawnRangeY * 1.5f),
                0f
            );

            attempts++;
            if (attempts > maxAttempts)
            {
                Debug.LogWarning("EnemySpawner: Could not find valid boss spawn position, using fallback");
                pos = transform.position + (playerTransform.position - transform.position).normalized * (minDistanceFromPlayer + 5f);
                break;
            }

        } while (playerTransform != null && Vector3.Distance(pos, playerTransform.position) < minDistanceFromPlayer * 1.2f);

        Instantiate(bossPrefab, pos, Quaternion.identity);
        activeEnemies++;

        Debug.Log($"EnemySpawner: Boss spawned at {pos}, Distance from player: {Vector3.Distance(pos, playerTransform.position)}");
    }



    private bool IsPositionValid(Vector3 pos)
    {
        // Check spacing between enemies
        foreach (Vector3 usedPos in usedSpawnPositions)
        {
            if (Vector3.Distance(pos, usedPos) < minEnemySpacing)
            {
                return false;
            }
        }

        // Check distance from player
        if (playerTransform != null)
        {
            float distToPlayer = Vector3.Distance(pos, playerTransform.position);
            if (distToPlayer < minDistanceFromPlayer)
            {
                return false;
            }
        }

        return true;
    }
}

