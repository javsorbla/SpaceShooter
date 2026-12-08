using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;

    [SerializeField] private float timeBetweenEnemies = 2f;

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
            yield return new WaitForSeconds(timeBetweenEnemies);

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }
    }
}