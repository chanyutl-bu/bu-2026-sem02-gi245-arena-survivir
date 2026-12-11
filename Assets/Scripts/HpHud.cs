using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HpHud : MonoBehaviour
{
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Slider hpBar;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private IntEventChannelSO hpChangedChannel;

    void OnEnable()
    {
        if (hpChangedChannel != null)
        {
            hpChangedChannel.Raised += HandleHpChanged;
        }

        if (playerHealth != null)
        {
            HandleHpChanged(playerHealth.CurrentHp);
        }
    }

    void OnDisable()
    {
        if (hpChangedChannel != null)
        {
            hpChangedChannel.Raised -= HandleHpChanged;
        }
    }

    private void HandleHpChanged(int currentHp)
    {
        int maxHp = playerHealth != null ? playerHealth.MaxHp : Mathf.Max(1, currentHp);

        if (hpText != null)
        {
            hpText.text = $"HP: {currentHp}/{maxHp}";
        }

        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = currentHp;
        }
    }
}
