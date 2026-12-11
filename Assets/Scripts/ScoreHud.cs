using TMPro;
using UnityEngine;

public class ScoreHud : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private ScoreTracker scoreTracker;
    [SerializeField] private IntEventChannelSO scoreChangedChannel;

    void OnEnable()
    {
        if (scoreChangedChannel != null)
        {
            scoreChangedChannel.Raised += HandleScoreChanged;
        }

        if (scoreTracker != null)
        {
            HandleScoreChanged(scoreTracker.Score);
        }
    }

    void OnDisable()
    {
        if (scoreChangedChannel != null)
        {
            scoreChangedChannel.Raised -= HandleScoreChanged;
        }
    }

    private void HandleScoreChanged(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {newScore}";
        }
    }
}
