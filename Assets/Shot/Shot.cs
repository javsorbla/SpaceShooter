using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private string targetTag = "Enemy";

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag)) return;

        if (other.TryGetComponent(out Health health))
        {
            health.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}