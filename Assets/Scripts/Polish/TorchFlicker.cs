using UnityEngine;

/// <summary>
/// แสงคบเพลิงดันเจียนกระพริบเบาๆ เพื่อสร้างบรรยากาศ (แยกอยู่ใน Polish/)
/// </summary>
public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 8f;
    [SerializeField] private float flickerAmplitude = 1.6f;
    [SerializeField] private float flickerSpeed = 7f;

    private Light pointLight;
    private float seed;

    void Awake()
    {
        pointLight = GetComponent<Light>();
        seed = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (pointLight == null) return;
        float noise = Mathf.PerlinNoise(seed, Time.time * flickerSpeed) * 2f - 1f;
        pointLight.intensity = baseIntensity + noise * flickerAmplitude;
    }
}
