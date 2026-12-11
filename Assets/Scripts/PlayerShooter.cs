using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public class PlayerShooter : MonoBehaviour
{
    [Header("Primary Fire")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.22f;

    [Header("AOE Skill (Q)")]
    [SerializeField] private float aoeRadius = 5f;
    [SerializeField] private int aoeDamage = 20;
    [SerializeField] private float aoeCooldown = 3f;
    [SerializeField] private GameObject aoeRingPrefab;
    [SerializeField] private EnemyRuntimeSet enemySet;

    [Header("Audio")]
    [SerializeField] private AudioSource playerSfx;
    [SerializeField] private AudioClip castClip;
    [SerializeField] private AudioClip aoeClip;

    [Header("Component Wiring")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerHealth health;

    private readonly List<DirtyEnemy> aoeTargetsBuffer = new List<DirtyEnemy>();
    private readonly ICombatCommand primaryFireCommand = new PrimaryFireCommand();
    private readonly ICombatCommand castAoeCommand = new CastAoeCommand();
    private ObjectPool<Bullet> bulletPool;
    private Transform poolRoot;
    private Transform inactiveRoot;
    private float nextFireTime;
    private float nextAoeTime;

    private void Awake()
    {
        var root = new GameObject("Bullet Pool");
        SceneManager.MoveGameObjectToScene(root, gameObject.scene);
        poolRoot = root.transform;

        inactiveRoot = new GameObject("Inactive Bullet Creation").transform;
        inactiveRoot.SetParent(poolRoot, false);
        inactiveRoot.gameObject.SetActive(false);

        bulletPool = new ObjectPool<Bullet>(
            createFunc: CreateInactiveBullet,
            actionOnRelease: bullet => bullet.gameObject.SetActive(false),
            actionOnDestroy: bullet => Destroy(bullet.gameObject));
    }

    private Bullet CreateInactiveBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, inactiveRoot);
        bullet.gameObject.SetActive(false);
        bullet.transform.SetParent(poolRoot, false);
        return bullet;
    }

    private void OnDestroy()
    {
        if (poolRoot == null) return;

        poolRoot.gameObject.SetActive(false);
        bulletPool.Clear();
        Destroy(poolRoot.gameObject);
    }

    private void LateUpdate()
    {
        if (input == null || !input.isActiveAndEnabled) return;

        if (input.IsFireHeld) ExecuteCommand(primaryFireCommand);
        if (input.AoeSkillPressed) ExecuteCommand(castAoeCommand);
    }

    public void ExecuteCommand(ICombatCommand command) => command.Execute(this);

    public void TryPrimaryFire()
    {
        if (!isActiveAndEnabled || (health != null && health.IsDead) ||
            Time.time < nextFireTime || bulletPrefab == null || firePoint == null) return;

        nextFireTime = Time.time + fireCooldown;
        Bullet bullet = bulletPool.Get();
        bullet.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);
        bullet.PrepareForFire(bulletPool.Release);
        bullet.gameObject.SetActive(true);
        if (playerSfx != null && castClip != null) playerSfx.PlayOneShot(castClip);
    }

    public void TryCastAoe()
    {
        if (!isActiveAndEnabled || (health != null && health.IsDead) || Time.time < nextAoeTime) return;

        nextAoeTime = Time.time + aoeCooldown;
        if (aoeRingPrefab != null)
        {
            Instantiate(aoeRingPrefab, transform.position + Vector3.up * 0.08f, Quaternion.identity);
        }
        if (playerSfx != null && aoeClip != null) playerSfx.PlayOneShot(aoeClip);

        CastAoeSkill();
    }

    private void CastAoeSkill()
    {
        if (enemySet == null) return;

        enemySet.CopyTo(aoeTargetsBuffer);

        for (int i = 0; i < aoeTargetsBuffer.Count; i++)
        {
            DirtyEnemy enemy = aoeTargetsBuffer[i];
            if (enemy == null || !enemy.isActiveAndEnabled) continue;

            if (Vector3.Distance(transform.position, enemy.transform.position) <= aoeRadius)
            {
                enemy.TakeDamage(aoeDamage);
            }
        }

        aoeTargetsBuffer.Clear();
    }
}
