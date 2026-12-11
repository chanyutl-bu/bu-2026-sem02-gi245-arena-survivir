using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private IntEventChannelSO scoreChangedChannel;

    private IAudioService audioService = new NullAudioService();

    public int Score { get; private set; }

    void Awake()
    {
        Score = 0;
    }

    public void Initialize(IAudioService service)
    {
        audioService = service ?? new NullAudioService();
    }

    public void AddScore(int pts)
    {
        Score += pts;
        audioService.PlayScore();

        if (scoreChangedChannel != null)
        {
            scoreChangedChannel.Raise(Score);
        }
    }
}
