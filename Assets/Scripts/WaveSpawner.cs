using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    [Header("Enemy Types & Spawn Points")]
    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private EnemyKind[] enemyKinds = { EnemyKind.Normal, EnemyKind.Fast };
    [SerializeField] private Transform[] spawnPoints;

    [Header("Scene Wiring")]
    [SerializeField] private GameBootstrap gameBootstrap;
    [SerializeField] private ScoreTracker scoreTracker;

    [Header("Events & Runtime Set")]
    [SerializeField] private IntEventChannelSO waveChangedChannel;
    [SerializeField] private EnemyRuntimeSet enemySet;

    private Func<PlayerHealth> targetProvider;

    public int CurrentWave { get; private set; }

    private void Start()
    {
        if (enemyFactory == null || enemyKinds.Length == 0)
        {
            Debug.LogError("Configure the enemy factory and at least one enemy kind.", this);
            enabled = false;
            return;
        }

        if (gameBootstrap == null)
        {
            Debug.LogError("Assign the GameBootstrap that provides the current player.", this);
            enabled = false;
            return;
        }

        foreach (EnemyKind kind in enemyKinds)
        {
            if (enemyFactory.Supports(kind)) continue;

            Debug.LogError($"The factory has no prefab for {kind}.", this);
            enabled = false;
            return;
        }

        targetProvider = gameBootstrap.GetCurrentPlayer;
    }

    private void HandleEnemyScoreReward(int points)
    {
        if (scoreTracker != null) scoreTracker.AddScore(points);
    }

    private void Update()
    {
        if (enemySet == null || enemySet.Count != 0) return;
        PlayerHealth player = targetProvider();
        if (player != null && player.IsDead) return;

        CurrentWave++;
        SpawnWave(CurrentWave * 3);
        if (waveChangedChannel != null) waveChangedChannel.Raise(CurrentWave);
    }

    private void SpawnWave(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;
        for (int i = 0; i < count; i++)
        {
            EnemyKind kind = enemyKinds[Random.Range(0, enemyKinds.Length)];
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector3 offset = new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
            enemyFactory.Spawn(kind, point.position + offset, targetProvider, HandleEnemyScoreReward);
        }
    }
}
