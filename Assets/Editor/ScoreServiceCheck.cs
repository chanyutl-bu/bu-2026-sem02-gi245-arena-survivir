using UnityEditor;
using UnityEngine;

public static class ScoreServiceCheck
{
    private class FakeAudioService : IAudioService
    {
        public int ScorePlayCount { get; private set; }
        public int HitPlayCount { get; private set; }

        public void PlayScore()
        {
            ScorePlayCount++;
        }

        public void PlayHit()
        {
            HitPlayCount++;
        }
    }

    [MenuItem("GI245/Test ScoreService")]
    public static void RunCheck()
    {
        var fakeAudio = new FakeAudioService();
        var service = new ScoreService(fakeAudio);

        service.AddScore(10);
        service.AddScore(5);

        bool scoreOk = service.Score == 15;
        bool callsOk = fakeAudio.ScorePlayCount == 2 && fakeAudio.HitPlayCount == 0;

        var silentService = new ScoreService(new NullAudioService());
        silentService.AddScore(10);
        silentService.AddScore(5);
        bool silentOk = silentService.Score == 15;

        string status = (scoreOk && callsOk && silentOk) ? "PASS" : "FAIL";
        Debug.Log($"[ScoreServiceCheck] {status} | Score={service.Score} (expected 15), ScorePlayCount={fakeAudio.ScorePlayCount} (expected 2), HitPlayCount={fakeAudio.HitPlayCount} (expected 0), SilentScore={silentService.Score} (expected 15)");
    }
}
