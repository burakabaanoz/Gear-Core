using UnityEngine;
using System;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGameStarted { get; private set; }

    public event Action OnWaveStarted;
    public event Action OnWaveEnded;
    public event Action OnAllWavesEnded; // Tüm dalgalar bittiðinde tetiklenecek
    public event Action OnGameOver;
    [SerializeField] private TMP_Text diamondTMP;

    [Header("Wave Settings")]
    public int currentWave = 0;
    public int maxWaves = 10;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // ShopManager’dan gelen elmaslarý TMP Text ile göster
        UIManager.Instance.RegisterDiamondText(diamondTMP);
    }

    public void StartWave()
    {
        if (currentWave >= maxWaves)
        {
            Debug.Log("Tüm waveler tamamlandý!");
            OnAllWavesEnded?.Invoke(); // tüm waveler bittiðinde event
            return;
        }

        isGameStarted = true;
        currentWave++;
        OnWaveStarted?.Invoke();
    }
    public void GameOver()
    {
        Debug.Log("Game Over tetiklendi");
        OnGameOver?.Invoke();
    }
    public void EndWave()
    {
        isGameStarted = false;
        OnWaveEnded?.Invoke();

        // Eðer son wave ise
        if (currentWave >= maxWaves)
        {
            OnAllWavesEnded?.Invoke();
        }
    }
}