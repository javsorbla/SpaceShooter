using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] private EnemySpawnEntry[] enemies;

    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;

    [Header("Difficulty")]
    [SerializeField] private float startInterval = 2f;
    [SerializeField] private float minInterval = 0.2f;
    [SerializeField] private float intervalReductionPerKill = 1f;

    private Coroutine spawnRoutine;

    private void OnEnable()
    {
        GameManager.OnGameOver += StopSpawning;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= StopSpawning;
    }

    private void Start()
    {
        spawnRoutine = StartCoroutine(InstantiateCoroutine());
    }

    private void StopSpawning()
    {
        if (spawnRoutine == null) return;

        StopCoroutine(spawnRoutine);
        spawnRoutine = null;
    }

    private IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(CurrentInterval());

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            Instantiate(PickEnemy(), instantiationPosition, Quaternion.identity);
        }
    }
    private float CurrentInterval()
    {
        float reduction = GameManager.Instance.Kills * intervalReductionPerKill;
        return Mathf.Max(minInterval, startInterval - reduction);
    }

    private GameObject PickEnemy()
    {
        float totalWeight = 0f;

        foreach (EnemySpawnEntry entry in enemies)
        {
            totalWeight += entry.Weight;
        }

        float roll = Random.Range(0f, totalWeight);

        foreach (EnemySpawnEntry entry in enemies)
        {
            roll -= entry.Weight;

            if (roll < 0f)
            {
                return entry.Prefab;
            }
        }

        return enemies[enemies.Length - 1].Prefab;
    }
}