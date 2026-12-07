using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// [w1-dirty] God-Class ตัวอย่างสำหรับ Week 1 — มัดรวม Health, Score, Wave Spawner, UI, Audio และ Scene Reload
/// ฝัง Bug Seeds: BS-01, BS-03, BS-04, BS-06, BS-08
/// </summary>
public class DirtyGameManager : MonoBehaviour
{
    // [BS-03] Singleton + static state ไม่ถูกรีเซ็ตอัตโนมัติเมื่อ Reload Scene
    public static DirtyGameManager Instance;
    public static int score = 0;
    public static int currentWave = 1;

    [Header("Player Health")]
    public int maxHp = 100;
    public int currentHp;
    public bool isGameOver = false;

    [Header("Wave Spawner")]
    public GameObject normalEnemyPrefab;
    public GameObject fastEnemyPrefab;
    public Transform[] spawnPoints;

    [Header("Audio")]
    public AudioClip hitClip;
    public AudioClip scoreClip;

    // [BS-01] ผูก UI ตรงๆ ผ่านชื่อ GameObject ใน Scene
    private TMP_Text hpText;
    private TMP_Text scoreText;
    private TMP_Text waveText;
    private Slider hpBar;
    private GameObject gameOverPanel;

    // [BS-04] Coupling กับ AudioSource ตรงๆ
    private AudioSource sfxSource;

    void Awake()
    {
        Instance = this;
        currentHp = maxHp;
        isGameOver = false;

        // [BS-04] ถ้าถอด AudioSource ออกจาก GameObject นี้ จะพังตอน DamagePlayer / AddScore
        sfxSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // [BS-01] ปิด Active หรือลบ HUDCanvas → GameObject.Find คืน null → NullReferenceException ทันที
        Transform hud = GameObject.Find("HUDCanvas").transform;
        hpText = hud.Find("HPText").GetComponent<TMP_Text>();
        scoreText = hud.Find("ScoreText").GetComponent<TMP_Text>();
        waveText = hud.Find("WaveText").GetComponent<TMP_Text>();
        hpBar = hud.Find("HPBar").GetComponent<Slider>();
        gameOverPanel = hud.Find("GameOverPanel").gameObject;

        gameOverPanel.SetActive(false);
        RefreshUI();
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                // [BS-03] Reload Scene แต่ static score และ static currentWave ยังค้างอยู่!
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        // [BS-06] สแกนหา DirtyEnemy ทั้ง Scene ทุกเฟรม
        if (FindObjectsOfType<DirtyEnemy>().Length == 0)
        {
            currentWave++;
            SpawnWave(currentWave * 3);
            RefreshUI();
        }
    }

    public void DamagePlayer(int amount)
    {
        if (isGameOver) return;

        // [BS-04] เล่นเสียงก่อนหักเลือด — ถ้า sfxSource เป็น null เมธอดนี้พังกลางทาง (HP ไม่ลด)
        sfxSource.PlayOneShot(hitClip);

        currentHp = Mathf.Max(0, currentHp - amount);
        if (currentHp <= 0)
        {
            isGameOver = true;
            gameOverPanel.SetActive(true);
        }

        RefreshUI();
    }

    public void AddScore(int pts)
    {
        score += pts;

        // [BS-04] ผูก AudioSource ตรงๆ
        sfxSource.PlayOneShot(scoreClip);
        RefreshUI();
    }

    private void SpawnWave(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        for (int i = 0; i < count; i++)
        {
            // [BS-08] switch เลือกชนิดศัตรู + Instantiate รัวๆ (รอแก้ด้วย Factory + ObjectPool ใน W3)
            int enemyType = Random.Range(0, 2);
            GameObject prefabToSpawn;
            switch (enemyType)
            {
                case 0:
                    prefabToSpawn = normalEnemyPrefab;
                    break;
                default:
                    prefabToSpawn = fastEnemyPrefab;
                    break;
            }

            Transform pt = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector3 offset = new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
            Instantiate(prefabToSpawn, pt.position + offset, Quaternion.identity);
        }
    }

    private void RefreshUI()
    {
        hpText.text = $"HP: {currentHp}/{maxHp}";
        scoreText.text = $"Score: {score}";
        waveText.text = $"Wave: {currentWave}";
        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = currentHp;
        }
    }
}
