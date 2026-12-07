using UnityEngine;

/// <summary>
/// กล้อง Top-Down Smooth Follow สำหรับ Dungeon Survivor (แยกอยู่ใน Polish/)
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 14f, -10f);
    [SerializeField] private float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 0.8f);
    }
}
