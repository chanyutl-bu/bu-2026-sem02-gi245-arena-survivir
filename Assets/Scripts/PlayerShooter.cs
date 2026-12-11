using System.Collections.Generic;
using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Primary Fire")]
    [SerializeField] private GameObject bulletPrefab;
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
    private float nextFireTime;
    private float nextAoeTime;

    void Update()
    {
        if (health != null && health.IsDead) return;
        if (input == null) return;

        if (input.IsFireHeld && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            if (playerSfx != null && castClip != null) playerSfx.PlayOneShot(castClip);
        }

        if (input.AoeSkillPressed && Time.time >= nextAoeTime)
        {
            nextAoeTime = Time.time + aoeCooldown;
            if (aoeRingPrefab != null)
            {
                Instantiate(aoeRingPrefab, transform.position + Vector3.up * 0.08f, Quaternion.identity);
            }
            if (playerSfx != null && aoeClip != null) playerSfx.PlayOneShot(aoeClip);

            CastAoeSkill();
        }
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
