
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Setup")]
    [SerializeField] private EnemyHealth enemyPrefab;
    [SerializeField] private PlayerHealth player;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [SerializeField] private bool autoSpawn = true;
    [SerializeField] private int maxAliveEnemies = 5;
    [SerializeField] private float initialSpawnDelay = 2f;
    [SerializeField] private float spawnInterval = 5f;

    private readonly List<EnemyHealth> activeEnemies =
        new List<EnemyHealth>();

    private Coroutine spawnRoutine;

    public int AliveEnemyCount
    {
        get
        {
            CleanupEnemyList();
            return activeEnemies.Count;
        }
    }

    private void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerHealth>();

        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner: Enemy prefab is missing.", this);
            return;
        }

        if (player == null)
        {
            Debug.LogError("EnemySpawner: PlayerHealth not found.", this);
            return;
        }

        if (autoSpawn)
            spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, initialSpawnDelay)
        );

        while (autoSpawn)
        {
            CleanupEnemyList();

            if (activeEnemies.Count < maxAliveEnemies)
                SpawnEnemy();

            yield return new WaitForSeconds(
                Mathf.Max(0.1f, spawnInterval)
            );
        }

        spawnRoutine = null;
    }

    public void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null)
            return;

        CleanupEnemyList();

        if (activeEnemies.Count >= maxAliveEnemies)
            return;

        Transform spawnPoint = GetSpawnPoint();

        EnemyHealth enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if (enemyAI != null)
            enemyAI.Setup(player);
        else
            Debug.LogWarning("Spawned enemy has no EnemyAI component.");

        activeEnemies.Add(enemy);
    }

    private Transform GetSpawnPoint()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int index = Random.Range(0, spawnPoints.Length);

            if (spawnPoints[index] != null)
                return spawnPoints[index];
        }

        return transform;
    }

    private void CleanupEnemyList()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
    }

    public void StopSpawning()
    {
        autoSpawn = false;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    public void StartSpawning()
    {
        if (spawnRoutine != null || enemyPrefab == null || player == null)
            return;

        autoSpawn = true;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }
}
