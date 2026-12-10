using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] private EnemySpawnEntry[] enemies;

    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;

    [Header("Difficulty")]
    [SerializeField] private float startInterval = 2f;
    [SerializeField] private float minInterval = 0.5f;
    [SerializeField] private float intervalReductionPerKill = 0.05f;

    public float CurrentInterval()
    {
        float reduction = GameManager.Instance.Kills * intervalReductionPerKill;
        return Mathf.Max(minInterval, startInterval - reduction);
    }

    public void SpawnRandomEnemy()
    {
        if (enemies.Length == 0)
        {
            Debug.LogError("EnemyInstantiator has no enemies assigned.", this);
            return;
        }

        float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
        float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

        Instantiate(PickEnemy(), new Vector3(randX, randY, 0f), Quaternion.identity);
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