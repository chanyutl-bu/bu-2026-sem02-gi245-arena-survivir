using TMPro;
using UnityEngine;

public class WaveHud : MonoBehaviour
{
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private IntEventChannelSO waveChangedChannel;

    void OnEnable()
    {
        if (waveChangedChannel != null)
        {
            waveChangedChannel.Raised += HandleWaveChanged;
        }

        if (waveSpawner != null)
        {
            HandleWaveChanged(waveSpawner.CurrentWave);
        }
    }

    void OnDisable()
    {
        if (waveChangedChannel != null)
        {
            waveChangedChannel.Raised -= HandleWaveChanged;
        }
    }

    private void HandleWaveChanged(int wave)
    {
        if (waveText != null)
        {
            waveText.text = $"Wave: {Mathf.Max(1, wave)}";
        }
    }
}
