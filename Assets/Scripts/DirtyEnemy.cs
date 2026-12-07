using UnityEngine;

/// <summary>
/// [w2-start] อัปเดตให้เรียก PlayerHealth และ ScoreTracker แทน DirtyGameManager.Instance
/// จุดเจ็บที่ส่งต่อ W2: เนื่องจากเป็น Prefab จึงลากสาย Scene Object ไม่ได้ ต้องพึ่ง FindObjectOfType (BS-02)
/// ยังคง BS-05 (Hardcoded stats), BS-07 (bool flags) และ BS-08 (Destroy) ไว้รอ W2–W3
/// </summary>
public class DirtyEnemy : MonoBehaviour
{
    // [BS-05] Hardcode ค่าสเตตัส (รอ EnemyDataSO ใน W2)
    public float moveSpeed = 3.2f;
    public int maxHp = 30;
    public int damage = 10;
    public int scoreReward = 10;
    public float attackRange = 1.6f;
    public float attackWindup = 0.4f;

    [Header("Visual Polish")]
    public GameObject deathVfxPrefab;

    // [BS-07] Spaghetti bool flags (รอ State Machine ใน W3)
    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isDead = false;

    private int currentHp;
    private PlayerHealth playerHealth;
    private ScoreTracker scoreTracker;
    private HitFlash hitFlash;

    void Start()
    {
        currentHp = maxHp;
        hitFlash = GetComponent<HitFlash>();

        // [BS-02] Prefab ไม่สามารถลาก Scene Reference ใน Inspector ได้ จึงยังต้องใช้ FindObjectOfType (รอแก้ใน W2)
        playerHealth = FindObjectOfType<PlayerHealth>();
        scoreTracker = FindObjectOfType<ScoreTracker>();
    }

    void Update()
    {
        if (isDead || isStunned || isAttacking) return;
        if (playerHealth == null || playerHealth.IsDead) return;

        float dist = Vector3.Distance(transform.position, playerHealth.transform.position);
        Vector3 lookDir = playerHealth.transform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            transform.forward = lookDir.normalized;
        }

        if (dist <= attackRange)
        {
            isAttacking = true;
            Invoke(nameof(ExecuteAttack), attackWindup);
            return;
        }

        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    private void ExecuteAttack()
    {
        // [BS-07] ยังจงใจไม่เช็ก isDead เพื่อเก็บไว้แก้ด้วย State Machine ใน W3
        isAttacking = false;
        if (playerHealth != null && Vector3.Distance(transform.position, playerHealth.transform.position) <= attackRange + 0.6f)
        {
            playerHealth.TakeDamage(damage);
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
            if (deathVfxPrefab != null)
            {
                Instantiate(deathVfxPrefab, transform.position + Vector3.up * 0.8f, Quaternion.identity);
            }

            if (scoreTracker != null)
            {
                scoreTracker.AddScore(scoreReward);
            }

            // [BS-08] Destroy ตรงๆ (รอ ObjectPool ใน W3)
            Destroy(gameObject);
        }
    }
}
