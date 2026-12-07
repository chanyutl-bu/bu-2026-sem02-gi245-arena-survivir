using UnityEngine;

/// <summary>
/// [w1-dirty] PlayerController มัดรวม Input + Movement + Aim + Shooting + AOE Skill + Animation (เพื่อแยกใน Part B)
/// ฝัง Bug Seeds: BS-03 (เรียก Singleton), BS-06 (FindObjectsOfType ใน AOE), BS-08 (Instantiate), BS-09 (Hardcoded Input)
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6.5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.22f;

    [Header("AOE Skill (Q)")]
    public float aoeRadius = 5f;
    public int aoeDamage = 20;
    public float aoeCooldown = 3f;
    public GameObject aoeRingPrefab;

    [Header("Animation & Audio")]
    public Animator animator;
    public AudioSource playerSfx;
    public AudioClip castClip;
    public AudioClip aoeClip;

    private float nextFireTime;
    private float nextAoeTime;

    void Update()
    {
        // [BS-03] พึ่ง Singleton ตรงๆ
        if (DirtyGameManager.Instance.isGameOver)
        {
            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
                animator.SetBool("IsDead", true);
            }
            return;
        }

        // 1. Input + 2. Movement
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 moveInput = new Vector3(h, 0f, v).normalized;
        transform.position += moveInput * moveSpeed * Time.deltaTime;

        AimTowardMouseOrMovement(moveInput);

        // 3. Primary Shooting — [BS-09] Hardcoded Input + [BS-08] Instantiate
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            if (playerSfx != null && castClip != null) playerSfx.PlayOneShot(castClip);
        }

        // 4. AOE Skill — [BS-09] Hardcoded KeyCode.Q + [BS-06] FindObjectsOfType
        if (Input.GetKeyDown(KeyCode.Q) && Time.time >= nextAoeTime)
        {
            nextAoeTime = Time.time + aoeCooldown;
            if (aoeRingPrefab != null) Instantiate(aoeRingPrefab, transform.position + Vector3.up * 0.08f, Quaternion.identity);
            if (playerSfx != null && aoeClip != null) playerSfx.PlayOneShot(aoeClip);

            foreach (DirtyEnemy enemy in FindObjectsOfType<DirtyEnemy>())
            {
                if (Vector3.Distance(transform.position, enemy.transform.position) <= aoeRadius)
                {
                    enemy.TakeDamage(aoeDamage);
                }
            }
        }

        // 5. Animation
        if (animator != null)
        {
            animator.SetFloat("Speed", moveInput.magnitude);
            animator.SetBool("IsDead", false);
        }
    }

    private void AimTowardMouseOrMovement(Vector3 moveInput)
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane ground = new Plane(Vector3.up, transform.position);
            if (ground.Raycast(ray, out float enter))
            {
                Vector3 hit = ray.GetPoint(enter);
                Vector3 dir = hit - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f)
                {
                    transform.forward = dir.normalized;
                    return;
                }
            }
        }

        if (moveInput.sqrMagnitude > 0.01f)
        {
            transform.forward = moveInput;
        }
    }
}
