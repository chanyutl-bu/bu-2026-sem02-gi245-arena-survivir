using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะ HP และสถานะการตายของ Player (แยกจาก DirtyGameManager)
/// หมายเหตุ W1: ยังจงใจผูก UI (BS-01) และ AudioSource (BS-04) ตรงๆ ผ่าน Inspector เพื่อรอแก้ใน W2
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    [Header("UI Wiring (W2 -> Event Channel)")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Slider hpBar;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Audio Wiring (W2 -> IAudioService)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip hitClip;

    public int CurrentHp { get; private set; }
    public bool IsDead { get; private set; }

    void Awake()
    {
        CurrentHp = maxHp;
        IsDead = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        RefreshUI();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        // [BS-04] ยังคง coupling กับ AudioSource ไว้รอ W2
        sfxSource.PlayOneShot(hitClip);

        CurrentHp = Mathf.Max(0, CurrentHp - amount);
        if (CurrentHp <= 0)
        {
            IsDead = true;
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (hpText != null)
        {
            hpText.text = $"HP: {CurrentHp}/{maxHp}";
        }

        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = CurrentHp;
        }
    }
}
