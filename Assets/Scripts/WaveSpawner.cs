using TMPro;
using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการนับ Wave และเสกศัตรู (ลบ static ออกแล้ว → ปิด BS-03)
/// ยังจงใจเก็บ BS-06 (FindObjectsOfType) ไว้รอ W2 และ BS-08 (switch + Instantiate) ไว้รอ W3
/// </summary>
public class WaveSpawner : MonoBehaviour
{
    [Header("Enemy Prefabs & Spawn Points")]
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField] private GameObject fastEnemyPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Scene Wiring")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private PlayerHealth playerHealth;

    public int CurrentWave { get; private set; }

    void Awake()
    {
        CurrentWave = 0;
        RefreshUI();
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead) return;

        // [BS-06] ยังใช้ FindObjectsOfType (รอเปลี่ยนเป็น EnemyRuntimeSet ใน W2)
        if (FindObjectsOfType<DirtyEnemy>().Length == 0)
        {
            CurrentWave++;
            SpawnWave(CurrentWave * 3);
            RefreshUI();
        }
    }

    private void SpawnWave(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        for (int i = 0; i < count; i++)
        {
            // [BS-08] switch + Instantiate (รอเปลี่ยนเป็น Factory + ObjectPool ใน W3)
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

            Transform pt = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector3 offset = new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
            Instantiate(prefabToSpawn, pt.position + offset, Quaternion.identity);
        }
    }

    private void RefreshUI()
    {
        if (waveText != null)
        {
            waveText.text = $"Wave: {Mathf.Max(1, CurrentWave)}";
        }
    }
}
