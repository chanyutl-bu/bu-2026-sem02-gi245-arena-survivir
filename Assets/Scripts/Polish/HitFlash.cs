using System.Collections;
using UnityEngine;

/// <summary>
/// ทำให้ศัตรูกระพริบสีสว่างชั่วคราวเมื่อโดนโจมตี (แยกอยู่ใน Polish/)
/// </summary>
public class HitFlash : MonoBehaviour
{
    [SerializeField] private float flashDuration = 0.08f;
    [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.35f, 1f);

    private Renderer[] renderers;
    private MaterialPropertyBlock propBlock;
    private Coroutine flashRoutine;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        propBlock = new MaterialPropertyBlock();
    }

    public void TriggerFlash()
    {
        if (!gameObject.activeInHierarchy) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        ApplyTint(flashColor, flashColor * 1.5f);
        yield return new WaitForSeconds(flashDuration);
        ApplyTint(Color.white, Color.black);
        flashRoutine = null;
    }

    void OnDisable()
    {
        if (flashRoutine == null) return;
        StopCoroutine(flashRoutine);
        flashRoutine = null;
        ApplyTint(Color.white, Color.black);
    }

    private void ApplyTint(Color baseTint, Color emission)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorId, baseTint);
            propBlock.SetColor(EmissionColorId, emission);
            renderers[i].SetPropertyBlock(propBlock);
        }
    }
}
