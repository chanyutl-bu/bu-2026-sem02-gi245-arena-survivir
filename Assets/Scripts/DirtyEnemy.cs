using UnityEngine;

/// <summary>
/// [w1-dirty] สคริปต์ศัตรูโครงกระดูกใน Dungeon Survivor
/// ฝัง Bug Seeds: BS-02, BS-03, BS-05, BS-07, BS-08
/// </summary>
public class DirtyEnemy : MonoBehaviour
{
    // [BS-05] Hardcode ค่าสเตตัสในสคริปต์ (รอแยกเป็น EnemyDataSO ใน W2)
    public float moveSpeed = 3.2f;
    public int maxHp = 30;
    public int damage = 10;
    public int scoreReward = 10;
    public float attackRange = 1.6f;
    public float attackWindup = 0.4f;

    [Header("Visual Polish")]
    public GameObject deathVfxPrefab;

    // [BS-07] Spaghetti bool flags ซ้อนกัน (รอแปลงเป็น State Machine ใน W3)
    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isDead = false;

    private int currentHp;
    private PlayerController player;
    private HitFlash hitFlash;

    void Start()
    {
        currentHp = maxHp;
        hitFlash = GetComponent<HitFlash>();

        // [BS-02] ถ้าเสก Player ช้ากว่า Enemy → player เป็น null แล้วพังใน Update() ทุกเฟรม
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (isDead || isStunned || isAttacking) return;

        // [BS-02] จงใจไม่ใส่ null guard ที่ player เพื่อให้ Repro BS-02 แสดง NullReferenceException ชัดเจน
        float dist = Vector3.Distance(transform.position, player.transform.position);
        Vector3 lookDir = player.transform.position - transform.position;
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
        // [BS-07] ลืมเช็ก isDead หลังหน่วงเวลา → ถ้ายิงศัตรูตายระหว่างง้างตี ศพยังตี Player ได้!
        isAttacking = false;
        if (player != null && Vector3.Distance(transform.position, player.transform.position) <= attackRange + 0.6f)
        {
            // [BS-03] เรียกผ่าน Singleton
            DirtyGameManager.Instance.DamagePlayer(damage);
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

            // [BS-03] ผูก Singleton ตรงๆ
            DirtyGameManager.Instance.AddScore(scoreReward);

            // [BS-08] Destroy ตรงๆ (รอเปลี่ยนเป็น Return to Pool ใน W3)
            Destroy(gameObject);
        }
    }
}
