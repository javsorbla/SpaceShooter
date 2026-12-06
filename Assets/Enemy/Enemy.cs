using UnityEngine;

[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private int contactDamage = 1;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDied += HandleDeath;
    }
    private void OnDisable()
    {
        health.OnDied -= HandleDeath;
    }
    
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Hola");
        if (!other.CompareTag("Player"))
        {
            Debug.Log("No salgas pls");
        }


        if (other.TryGetComponent(out Health playerHealth))
        {
            playerHealth.TakeDamage(contactDamage);
            Debug.Log("Choque jugador");
        }
        Destroy(gameObject);
    }

    private void HandleDeath()
    {
        GameManager.Instance.AddScore(scoreValue);
        Destroy(gameObject);
    }
}