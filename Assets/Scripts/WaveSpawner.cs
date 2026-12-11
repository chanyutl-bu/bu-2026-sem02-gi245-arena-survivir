using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Enemy Prefabs & Spawn Points")]
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField] private GameObject fastEnemyPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Scene Wiring")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private ScoreTracker scoreTracker;

    [Header("Events & Runtime Set")]
    [SerializeField] private IntEventChannelSO waveChangedChannel;
    [SerializeField] private EnemyRuntimeSet enemySet;

    public int CurrentWave { get; private set; }

    void Awake()
    {
        CurrentWave = 0;
    }

    public void RegisterPlayer(PlayerHealth player)
    {
        playerHealth = player;
    }

    private PlayerHealth GetActivePlayer()
    {
        if (playerHealth == null || !playerHealth.isActiveAndEnabled)
        {
            return null;
        }

        return playerHealth;
    }

    private void HandleEnemyScoreReward(int points)
    {
        if (scoreTracker != null)
        {
            scoreTracker.AddScore(points);
        }
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead) return;
        if (enemySet == null) return;

        if (enemySet.Count == 0)
        {
            CurrentWave++;
            SpawnWave(CurrentWave * 3);

            if (waveChangedChannel != null)
            {
                waveChangedChannel.Raise(CurrentWave);
            }
        }
    }

    private void SpawnWave(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        for (int i = 0; i < count; i++)
        {
            int enemyType = Random.Range(0, 2);
            GameObject prefabToSpawn;
            switch (enemyType)
            {
                case 0:
                    prefabToSpawn = normalEnemyPrefab;
                    break;
                default:
                    prefabToSpawn = fastEnemyPrefab;
                    break;
            }

            if (prefabToSpawn == null) continue;

            Transform pt = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector3 offset = new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
            GameObject enemyObj = Instantiate(prefabToSpawn, pt.position + offset, Quaternion.identity);

            if (enemyObj.TryGetComponent<DirtyEnemy>(out DirtyEnemy enemy))
            {
                enemy.Initialize(GetActivePlayer, HandleEnemyScoreReward);
            }
        }
    }
}
