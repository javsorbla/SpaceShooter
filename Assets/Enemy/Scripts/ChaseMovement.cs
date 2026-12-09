using UnityEngine;

public class ChaseMovement : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private float horizontalSpeed = 3f;

    private Transform target;

    private void Start()
    {
        Player player = FindAnyObjectByType<Player>();

        if (player != null)
        {
            target = player.transform;
        }
    }

    private void Update()
    {
        Vector3 position = transform.position;
        position.y -= fallSpeed * Time.deltaTime;

        if (target != null && target.gameObject.activeInHierarchy)
        {
            position.x = Mathf.MoveTowards(position.x, target.position.x, horizontalSpeed * Time.deltaTime);
        }

        transform.position = position;
    }
}