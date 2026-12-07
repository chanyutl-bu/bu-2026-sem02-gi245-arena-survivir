using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการยิง Arcane Bolt และสกิล AOE (Q)
/// ยังจงใจเก็บ BS-06 (FindObjectsOfType ใน AOE) ไว้รอ W2 และ BS-08 (Instantiate) ไว้รอ W3
/// </summary>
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

    [Header("Audio")]
    [SerializeField] private AudioSource playerSfx;
    [SerializeField] private AudioClip castClip;
    [SerializeField] private AudioClip aoeClip;

    [Header("Component Wiring")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerHealth health;

    private float nextFireTime;
    private float nextAoeTime;

    void Update()
    {
        if (health != null && health.IsDead) return;
        if (input == null) return;

        if (input.IsFireHeld && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            // [BS-08] Instantiate ตรงๆ (รอ ObjectPool ใน W3)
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
        // [BS-06] ยังใช้ FindObjectsOfType (รอเปลี่ยนเป็น EnemyRuntimeSet ใน W2)
        foreach (DirtyEnemy enemy in FindObjectsOfType<DirtyEnemy>())
        {
            if (Vector3.Distance(transform.position, enemy.transform.position) <= aoeRadius)
            {
                enemy.TakeDamage(aoeDamage);
            }
        }
    }
}
