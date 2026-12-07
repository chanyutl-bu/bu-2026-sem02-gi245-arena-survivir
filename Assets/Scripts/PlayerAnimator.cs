using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการส่งค่าเข้า Animator
/// </summary>
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerHealth health;

    void Update()
    {
        if (animator == null) return;

        bool isDead = health != null && health.IsDead;
        float speed = (!isDead && input != null) ? input.MoveInput.magnitude : 0f;

        animator.SetFloat("Speed", speed);
        animator.SetBool("IsDead", isDead);
    }
}
