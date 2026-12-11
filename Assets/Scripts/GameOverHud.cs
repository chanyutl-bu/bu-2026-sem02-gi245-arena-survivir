using UnityEngine;

public class GameOverHud : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private VoidEventChannelSO playerDiedChannel;

    void OnEnable()
    {
        if (playerDiedChannel != null)
        {
            playerDiedChannel.Raised += HandlePlayerDied;
        }

        if (gameOverPanel != null)
        {
            bool isDead = playerHealth != null && playerHealth.IsDead;
            gameOverPanel.SetActive(isDead);
        }
    }

    void OnDisable()
    {
        if (playerDiedChannel != null)
        {
            playerDiedChannel.Raised -= HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}
