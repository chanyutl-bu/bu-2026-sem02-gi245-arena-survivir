using UnityEngine;

/// <summary>
/// เอฟเฟกต์วงคลื่นสกิล AOE (Q) ขยายตัวแล้วสลายไป (แยกอยู่ใน Polish/)
/// </summary>
public class AoeRingVisual : MonoBehaviour
{
    [SerializeField] private float startScale = 0.8f;
    [SerializeField] private float targetRadius = 5f;
    [SerializeField] private float duration = 0.32f;

    private float elapsed;

    void Start()
    {
        transform.localScale = new Vector3(startScale, 0.08f, startScale);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float diameter = Mathf.Lerp(startScale, targetRadius * 2f, 1f - Mathf.Pow(1f - t, 2f));
        transform.localScale = new Vector3(diameter, 0.08f, diameter);

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
