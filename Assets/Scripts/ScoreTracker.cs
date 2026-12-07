using TMPro;
using UnityEngine;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการนับคะแนน (ลบ static ออกแล้ว → ปิด BS-03)
/// หมายเหตุ W1: ยังจงใจผูก UI (BS-01) และ AudioSource (BS-04) ตรงๆ เพื่อรอแก้ใน W2
/// </summary>
public class ScoreTracker : MonoBehaviour
{
    [Header("UI Wiring (W2 -> Event Channel)")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Audio Wiring (W2 -> IAudioService)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip scoreClip;

    public int Score { get; private set; }

    void Awake()
    {
        Score = 0;
        RefreshUI();
    }

    public void AddScore(int pts)
    {
        Score += pts;

        // [BS-04] ยังคง coupling กับ AudioSource ไว้รอ W2
        sfxSource.PlayOneShot(scoreClip);
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {Score}";
        }
    }
}
