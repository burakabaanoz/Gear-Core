using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;
public class EnemySpawner : MonoBehaviour
{
    public EnemyBehavior enemyPrefab;
    [Header("Master Enemy List")]
    public EnemyData[] allEnemyTypes;
    public EnemyData[] enemyTypes;
    public Transform[] spawnPoints;
    public GameObject onShop;
    public GameObject onWaveBlock;
    public int enemiesPerWave = 5;
    public float spawnInterval = 1.5f;

    [Header("Wave Settings")]
    private int currentWave = 0;

    [Header("UI")]
    public TextMeshProUGUI waveAnnouncementText;
    public TextMeshProUGUI waveText;
    public Image waveProgressFill;
    private int totalEnemiesThisWave;
    private int spawnedThisWave;
    private bool waveActive;
    public TextMeshProUGUI healthCountText;

    [Header("Base Health")]
    public int maxBaseHealth = 10;
    private int currentBaseHealth;

    public static EnemySpawner Instance;
    private void Start()
    {
        BuildEnemyPoolForCurrentLevel();
        waveProgressFill.fillAmount = (float)currentBaseHealth / maxBaseHealth;
        currentBaseHealth = maxBaseHealth;
        UpdateBaseHealthBar();
    }
    private void Update()
    {

        if (!waveActive) return;

        int aliveEnemies = EnemyManager.Instance.GetAllEnemies().Count;

        if (spawnedThisWave >= enemiesPerWave && aliveEnemies == 0)
        {
            EndWave();
        }
    }
  
        private void Awake()
    {
        Instance = this;
    }

    public void StartWave()
    {
        if (waveActive) return;
        

        waveProgressFill.transform.localScale = Vector3.one * 1.1f;
        waveProgressFill.transform.DOScale(1f, 0.3f);
        currentWave++;
        totalEnemiesThisWave = enemiesPerWave;
        waveProgressFill.fillAmount = 1f;
        // Zorluk artýþý
        enemiesPerWave = 5 + (currentWave * 2);
        spawnInterval = Mathf.Clamp(1.5f - currentWave * 0.1f, 0.5f, 1.5f);

        GameManager.Instance.StartWave();

        onShop.SetActive(false);
        onWaveBlock.SetActive(true);

        spawnedThisWave = 0;
        waveActive = true;

        UpdateWaveUI();

        StartCoroutine(SpawnWave());
    }
    void UpdateWaveUI()
    {
        waveText.text = "Wave " + currentWave + " / " + GameManager.Instance.maxWaves;
    }

    IEnumerator SpawnWave()
    {
        waveAnnouncementText.text = "WAVE " + currentWave;
        waveAnnouncementText.alpha = 0;
        waveAnnouncementText.transform.localScale = Vector3.one * 1.3f;
        // Fade in
        waveAnnouncementText.DOFade(1, 0.5f);

        // Biraz bekle
        yield return new WaitForSeconds(1.5f);
        waveAnnouncementText.transform.DOScale(1f, 0.5f);
        // Fade out
        waveAnnouncementText.DOFade(0, 0.5f);

        yield return new WaitForSeconds(0.5f);

        while (spawnedThisWave < enemiesPerWave)
        {
            SpawnEnemy();
            spawnedThisWave++;

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        EnemyData data = Instantiate(
            enemyTypes[Random.Range(0, enemyTypes.Length)]
        );

        float hpMultiplier = 1f;

        if (GameplayLevelBootstrap.CurrentLevelData != null)
            hpMultiplier = GameplayLevelBootstrap.CurrentLevelData.enemyHealthMultiplier;

        data.enemyMaxHealth *= hpMultiplier;
        data.enemyHealth = data.enemyMaxHealth;

        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

        EnemyBehavior enemy = Instantiate(enemyPrefab, spawn.position, Quaternion.identity);
        enemy.data = data;
        enemy.transform.eulerAngles = new Vector3(0, 180, 0);
    }


    void EndWave()
    {
        GameManager.Instance.EndWave();
        onShop.SetActive(true);
        onWaveBlock.SetActive(false);
        waveActive = false;

        Debug.Log("Wave bitti!");
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    public void DamageBase(int damage)
    {
        currentBaseHealth -= damage;
        currentBaseHealth = Mathf.Clamp(currentBaseHealth, 0, maxBaseHealth);

        UpdateBaseHealthBar();
        UpdateBaseHealthText();

        if (currentBaseHealth <= 0)
        {
            Debug.Log("Base öldü!");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }   
        }
    }

    private void UpdateBaseHealthBar()
    {
        float progress = (float)currentBaseHealth / maxBaseHealth;
        waveProgressFill.DOFillAmount(progress, 0.2f);
    }
    private void UpdateBaseHealthText()
    {
        healthCountText.text = "Can : " + currentBaseHealth.ToString();
    }
    private void BuildEnemyPoolForCurrentLevel()
    {
        List<EnemyData> allowedEnemies = new List<EnemyData>();

        // Oyuncunun O AN GÝRDÝÐÝ bölümü al
        int currentPlayingLevel = LevelProgressManager.Instance != null ? LevelProgressManager.Instance.SelectedLevel : 1;

        foreach (EnemyData enemy in allEnemyTypes)
        {
            // Oynanan bölüm, düþmanýn çýkma seviyesine eþit veya büyükse listeye al
            if (enemy != null && currentPlayingLevel >= enemy.unlockAtLevel)
            {
                allowedEnemies.Add(enemy);
            }
        }

        // Filtrelenmiþ listeyi aktif düþman dizisine aktar
        enemyTypes = allowedEnemies.ToArray();

        Debug.Log($"Düþman havuzu oluþturuldu. Bu bölümde çýkacak düþman türü sayýsý: {enemyTypes.Length}");
    }
}
