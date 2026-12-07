using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการอ่าน Input (แยกจาก PlayerController)
/// ยังจงใจเก็บ BS-09 (Hardcoded Input) ไว้รอแปลงเป็น Command Pattern ใน W3
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    public Vector3 MoveInput { get; private set; }
    public bool IsFireHeld { get; private set; }
    public bool AoeSkillPressed { get; private set; }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        MoveInput = new Vector3(h, 0f, v).normalized;

        // [BS-09] Hardcoded Input (รอ W3)
        IsFireHeld = Input.GetMouseButton(0);
        AoeSkillPressed = Input.GetKeyDown(KeyCode.Q);
    }
}
