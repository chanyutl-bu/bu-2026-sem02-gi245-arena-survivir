using System;
using UnityEngine;

public class DirtyEnemy : MonoBehaviour
{
    [Header("Data & Runtime Set")]
    [SerializeField] private EnemyDataSO data;
    [SerializeField] private EnemyRuntimeSet enemySet;

    [Header("Visual Polish")]
    public GameObject deathVfxPrefab;

    private IEnemyState chase;
    private IEnemyState dead;
    private IEnemyState currentState;
    private int currentHp;
    private Func<PlayerHealth> targetProvider;
    private Action<int> scoreCallback;
    private Action<DirtyEnemy> returnToPool;
    private HitFlash hitFlash;

    private float MoveSpeed => data != null ? data.MoveSpeed : 3.2f;
    private int MaxHp => data != null ? data.MaxHp : 30;
    private int ScoreReward => data != null ? data.ScoreReward : 10;
    internal int Damage => data != null ? data.Damage : 10;
    internal float AttackRange => data != null ? data.AttackRange : 1.6f;
    internal float AttackWindup => data != null ? data.AttackWindup : 0.4f;
    internal IEnemyState Chase => chase;

    private void Awake() => hitFlash = GetComponent<HitFlash>();

    private void OnEnable()
    {
        if (currentState != null && currentState != dead && enemySet != null)
        {
            enemySet.Add(this);
        }
    }

    private void OnDisable()
    {
        if (enemySet != null) enemySet.Remove(this);
    }

    public void PrepareForSpawn(
        Func<PlayerHealth> getTarget, Action<int> onScore, Action<DirtyEnemy> release)
    {
        EnsureStates();
        currentHp = MaxHp;
        targetProvider = getTarget;
        scoreCallback = onScore;
        returnToPool = release;
        ChangeState(chase);
    }

    private void EnsureStates()
    {
        if (chase != null) return;

        chase = new ChaseState(this, CreateAttackState());
        dead = new DeadState();
    }

    internal virtual IEnemyState CreateAttackState() => new WindupState(this);

    internal void ChangeState(IEnemyState next)
    {
        currentState?.Exit();
        currentState = next;
        currentState.Enter();
    }

    internal PlayerHealth ResolveTarget()
    {
        PlayerHealth target = targetProvider?.Invoke();
        if (target == null || !target.isActiveAndEnabled || target.IsDead)
        {
            return null;
        }

        return target;
    }

    internal float DistanceTo(PlayerHealth target) =>
        Vector3.Distance(transform.position, target.transform.position);

    internal void FaceTarget(PlayerHealth target)
    {
        Vector3 lookDir = target.transform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            transform.forward = lookDir.normalized;
        }
    }

    internal void MoveForward(float deltaTime) =>
        transform.position += transform.forward * MoveSpeed * deltaTime;

    private void Update() => currentState?.Tick(Time.deltaTime);

    public void TakeDamage(int dmg)
    {
        if (!isActiveAndEnabled || currentState == null || currentState == dead) return;

        currentHp -= dmg;
        if (hitFlash != null) hitFlash.TriggerFlash();
        if (currentHp > 0) return;

        ChangeState(dead);
        FinishDeath();
    }

    private void FinishDeath()
    {
        if (enemySet != null) enemySet.Remove(this);
        try
        {
            if (deathVfxPrefab != null)
            {
                Instantiate(deathVfxPrefab, transform.position + Vector3.up * 0.8f, Quaternion.identity);
            }

            scoreCallback?.Invoke(ScoreReward);
        }
        finally
        {
            returnToPool(this);
        }
    }
}
