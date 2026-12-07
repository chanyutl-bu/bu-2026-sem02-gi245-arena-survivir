using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// [w2-start] รับผิดชอบเฉพาะการกด R เพื่อ Reload Scene เมื่อ Player ตาย
/// </summary>
public class GameReloader : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
