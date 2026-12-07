using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการเคลื่อนที่และการหันหน้าของ Player
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerHealth health;

    void Update()
    {
        if (health != null && health.IsDead) return;
        if (input == null) return;

        Vector3 move = input.MoveInput;
        transform.position += move * moveSpeed * Time.deltaTime;

        AimTowardMouseOrMovement(move);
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
