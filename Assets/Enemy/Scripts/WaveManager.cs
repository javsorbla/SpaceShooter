using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyInstantiator spawner;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Enemies per wave")]
    [SerializeField] private int baseEnemyCount = 8;
    [SerializeField] private int extraEnemiesPerWave = 4;

    [Header("Boss")]
    [SerializeField] private int bossBaseHealth = 30;
    [SerializeField] private int bossExtraHealthPerWave = 20;

    [Header("Timing")]
    [SerializeField] private float startDelay = 1.5f;
    [SerializeField] private float bannerDuration = 2f;
    [SerializeField] private float bossDelay = 2f;
    [SerializeField] private float betweenWavesDelay = 2f;

    public static event Action<int> OnWaveStarted;
    public static event Action<int> OnWaveCleared;

    private Coroutine waveRoutine;
    private int currentWave;
    private bool bossDefeated;

    private void OnEnable()
    {
        GameManager.OnGameOver += StopWaves;
        Boss.OnDefeated += HandleBossDefeated;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= StopWaves;
        Boss.OnDefeated -= HandleBossDefeated;
    }

    private void Start()
    {
        waveRoutine = StartCoroutine(WaveRoutine());
    }

    private void StopWaves()
    {
        if (waveRoutine == null) return;

        StopCoroutine(waveRoutine);
        waveRoutine = null;
    }

    private void HandleBossDefeated()
    {
        bossDefeated = true;
    }

    private IEnumerator WaveRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            currentWave++;
            OnWaveStarted?.Invoke(currentWave);
            yield return new WaitForSeconds(bannerDuration);

            yield return SpawnEnemies();

            yield return new WaitForSeconds(bossDelay);

            SpawnBoss();
            yield return new WaitUntil(() => bossDefeated);

            OnWaveCleared?.Invoke(currentWave);
            yield return new WaitForSeconds(betweenWavesDelay);
        }
    }

    private IEnumerator SpawnEnemies()
    {
        int enemyCount = baseEnemyCount + extraEnemiesPerWave * (currentWave - 1);

        for (int i = 0; i < enemyCount; i++)
        {
            spawner.SpawnRandomEnemy();
            yield return new WaitForSeconds(spawner.CurrentInterval());
        }
    }

    private void SpawnBoss()
    {
        bossDefeated = false;

        GameObject boss = Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
        int bossHealth = bossBaseHealth + bossExtraHealthPerWave * (currentWave - 1);
        boss.GetComponent<Health>().SetMaxHealth(bossHealth);
    }
}