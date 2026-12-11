using System;
using UnityEngine;

public class DirtyEnemy : MonoBehaviour
{
    [Header("Data & Runtime Set")]
    [SerializeField] private EnemyDataSO data;
    [SerializeField] private EnemyRuntimeSet enemySet;

    [Header("Visual Polish")]
    public GameObject deathVfxPrefab;

    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isDead = false;

    private int currentHp;
    private Func<PlayerHealth> targetProvider;
    private Action<int> scoreCallback;
    private HitFlash hitFlash;

    private float MoveSpeed => data != null ? data.MoveSpeed : 3.2f;
    private int MaxHp => data != null ? data.MaxHp : 30;
    private int Damage => data != null ? data.Damage : 10;
    private int ScoreReward => data != null ? data.ScoreReward : 10;
    private float AttackRange => data != null ? data.AttackRange : 1.6f;
    private float AttackWindup => data != null ? data.AttackWindup : 0.4f;

    void Awake()
    {
        currentHp = MaxHp;
        hitFlash = GetComponent<HitFlash>();
    }

    void OnEnable()
    {
        if (!isDead && enemySet != null)
        {
            enemySet.Add(this);
        }
    }

    void OnDisable()
    {
        if (enemySet != null)
        {
            enemySet.Remove(this);
        }
    }

    public void Initialize(Func<PlayerHealth> targetProvider, Action<int> scoreCallback)
    {
        this.targetProvider = targetProvider;
        this.scoreCallback = scoreCallback;
    }

    private PlayerHealth ResolveTarget()
    {
        PlayerHealth target = targetProvider != null ? targetProvider() : null;
        if (target == null || !target.isActiveAndEnabled)
        {
            return null;
        }

        return target;
    }

    void Update()
    {
        if (isDead || isStunned || isAttacking) return;

        PlayerHealth target = ResolveTarget();
        if (target == null || target.IsDead) return;

        float dist = Vector3.Distance(transform.position, target.transform.position);
        Vector3 lookDir = target.transform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            transform.forward = lookDir.normalized;
        }

        if (dist <= AttackRange)
        {
            isAttacking = true;
            Invoke(nameof(ExecuteAttack), AttackWindup);
            return;
        }

        transform.position += transform.forward * MoveSpeed * Time.deltaTime;
    }

    private void ExecuteAttack()
    {
        isAttacking = false;

        PlayerHealth target = ResolveTarget();
        if (target != null && !target.IsDead &&
            Vector3.Distance(transform.position, target.transform.position) <= AttackRange + 0.6f)
        {
            target.TakeDamage(Damage);
        }
    }

    public void TakeDamage(int dmg)
    {
        if (isDead) return;

        currentHp -= dmg;
        if (hitFlash != null) hitFlash.TriggerFlash();

        if (currentHp <= 0)
        {
            isDead = true;
            if (enemySet != null)
            {
                enemySet.Remove(this);
            }

            if (deathVfxPrefab != null)
            {
                Instantiate(deathVfxPrefab, transform.position + Vector3.up * 0.8f, Quaternion.identity);
            }

            scoreCallback?.Invoke(ScoreReward);

            Destroy(gameObject);
        }
    }
}
