using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Setup")]
    [SerializeField] private EnemyHealth enemyPrefab;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private EnemyHealth[] initialEnemies;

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

    public void Configure(
        EnemyHealth prefab,
        PlayerHealth target,
        Transform[] points,
        EnemyHealth[] existingEnemies,
        int maxAlive,
        bool enableAutoSpawn,
        float initialDelay,
        float interval)
    {
        enemyPrefab = prefab;
        player = target;
        spawnPoints = points;
        initialEnemies = existingEnemies;
        maxAliveEnemies = Mathf.Max(1, maxAlive);
        autoSpawn = enableAutoSpawn;
        initialSpawnDelay = Mathf.Max(0f, initialDelay);
        spawnInterval = Mathf.Max(0.1f, interval);
    }

    private void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerHealth>();

        if (initialEnemies != null)
        {
            foreach (EnemyHealth existing in initialEnemies)
            {
                if (existing != null && !existing.IsDead && !activeEnemies.Contains(existing))
                    activeEnemies.Add(existing);
            }
        }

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

        if (autoSpawn && !player.IsDead)
            spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, initialSpawnDelay));

        while (autoSpawn)
        {
            if (player == null || player.IsDead)
                break;

            CleanupEnemyList();

            int safeMaximum = Mathf.Max(1, maxAliveEnemies);
            if (activeEnemies.Count < safeMaximum)
                SpawnEnemy();

            yield return new WaitForSeconds(Mathf.Max(0.1f, spawnInterval));
        }

        autoSpawn = false;
        spawnRoutine = null;
    }

    public void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null || player.IsDead)
            return;

        CleanupEnemyList();

        if (activeEnemies.Count >= Mathf.Max(1, maxAliveEnemies))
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
            Debug.LogWarning("Spawned enemy has no EnemyAI component.", enemy);

        activeEnemies.Add(enemy);
    }

    private Transform GetSpawnPoint()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int startIndex = Random.Range(0, spawnPoints.Length);

            for (int offset = 0; offset < spawnPoints.Length; offset++)
            {
                int index = (startIndex + offset) % spawnPoints.Length;

                if (spawnPoints[index] != null)
                    return spawnPoints[index];
            }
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
        if (spawnRoutine != null || enemyPrefab == null ||
            player == null || player.IsDead)
            return;

        autoSpawn = true;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }
}
