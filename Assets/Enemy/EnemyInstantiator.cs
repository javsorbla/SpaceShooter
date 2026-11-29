using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [SerializeField] float timeBetweenEnemies = 2f;
    
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenEnemies);

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantationPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantationPosition, Quaternion.identity);
        }
    }
}
