using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private ScoreTracker scoreTracker;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip scoreClip;
    [SerializeField] private AudioClip hitClip;

    void Awake()
    {
        IAudioService audioService = sfxSource != null
            ? (IAudioService)new UnityAudioService(sfxSource, scoreClip, hitClip)
            : new NullAudioService();

        if (scoreTracker != null)
        {
            scoreTracker.Initialize(audioService);
        }

        if (playerHealth != null)
        {
            playerHealth.Initialize(audioService);
        }
    }
}
