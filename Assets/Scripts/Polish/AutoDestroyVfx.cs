using UnityEngine;

/// <summary>
/// ทำลาย VFX ชั่วคราวหลังเล่นจบ (แยกอยู่ใน Polish/)
/// </summary>
public class AutoDestroyVfx : MonoBehaviour
{
    [SerializeField] private float lifetime = 1.2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
