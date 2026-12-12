using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public enum EnemyKind { Normal, Fast }

public sealed class EnemyFactory : MonoBehaviour
{
    [Serializable]
    private struct EnemyRegistration
    {
        public EnemyKind kind;
        public DirtyEnemy prefab;
    }

    [SerializeField] private EnemyRegistration[] registrations = Array.Empty<EnemyRegistration>();

    private readonly Dictionary<EnemyKind, ObjectPool<DirtyEnemy>> pools = new();
    private Transform poolRoot;
    private Transform inactiveRoot;

    private void Awake()
    {
        poolRoot = new GameObject("Enemy Pool").transform;
        poolRoot.SetParent(transform, false);
        inactiveRoot = new GameObject("Inactive Enemy Creation").transform;
        inactiveRoot.SetParent(poolRoot, false);
        inactiveRoot.gameObject.SetActive(false);

        foreach (EnemyRegistration entry in registrations)
        {
            DirtyEnemy prefab = entry.prefab;
            if (prefab == null || pools.ContainsKey(entry.kind))
            {
                Debug.LogError($"Invalid enemy prefab registration for {entry.kind}.", this);
                continue;
            }

            pools.Add(entry.kind, new ObjectPool<DirtyEnemy>(
                createFunc: () => CreateInactiveEnemy(prefab),
                actionOnRelease: enemy => enemy.gameObject.SetActive(false),
                actionOnDestroy: enemy => Destroy(enemy.gameObject)));
        }
    }

    public bool Supports(EnemyKind kind) => pools.ContainsKey(kind);

    public DirtyEnemy Spawn(
        EnemyKind kind, Vector3 position, Func<PlayerHealth> targetProvider, Action<int> onScore)
    {
        ObjectPool<DirtyEnemy> pool = pools[kind];
        DirtyEnemy enemy = pool.Get();
        enemy.transform.SetPositionAndRotation(position, Quaternion.identity);
        enemy.PrepareForSpawn(targetProvider, onScore, pool.Release);
        enemy.gameObject.SetActive(true);
        return enemy;
    }

    private DirtyEnemy CreateInactiveEnemy(DirtyEnemy prefab)
    {
        DirtyEnemy enemy = Instantiate(prefab, inactiveRoot);
        enemy.gameObject.SetActive(false);
        enemy.transform.SetParent(poolRoot, false);
        return enemy;
    }

    private void OnDestroy()
    {
        if (poolRoot == null) return;

        poolRoot.gameObject.SetActive(false);
        foreach (ObjectPool<DirtyEnemy> pool in pools.Values) pool.Clear();
        Destroy(poolRoot.gameObject);
    }
}
