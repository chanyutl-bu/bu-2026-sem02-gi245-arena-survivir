public class ScoreService
{
    private readonly IAudioService audioService;

    public int Score { get; private set; }

    public ScoreService(IAudioService audioService)
    {
        this.audioService = audioService ?? new NullAudioService();
    }

    public void AddScore(int pts)
    {
        Score += pts;
        audioService.PlayScore();
    }
}
