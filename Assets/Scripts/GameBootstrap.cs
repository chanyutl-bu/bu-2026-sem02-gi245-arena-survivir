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

    private IAudioService audioService = new NullAudioService();

    void Awake()
    {
        audioService = sfxSource != null
            ? (IAudioService)new UnityAudioService(sfxSource, scoreClip, hitClip)
            : new NullAudioService();

        if (scoreTracker != null)
        {
            scoreTracker.Initialize(audioService);
        }

        RegisterPlayer(playerHealth);
    }

    public PlayerHealth GetCurrentPlayer() => playerHealth;

    public void RegisterPlayer(PlayerHealth player)
    {
        playerHealth = player;
        if (playerHealth != null)
        {
            playerHealth.Initialize(audioService);
        }
    }
}
