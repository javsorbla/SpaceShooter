using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private string targetTag = "Enemy";

    [Header("Effects")]
    [SerializeField] private GameObject impactPrefab;

    public int Damage => damage;
    public string TargetTag => targetTag;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag)) return;

        Instantiate(impactPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}