using UnityEngine;

[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private int scoreValue = 100;
    
    [Header("Combat")]
    [SerializeField] private int contactDamage = 1; // damage inflicted to player on contact

    [Header("Audio")]
    [SerializeField] private AudioClip hitClip;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    private Health health;

    public int ContactDamage => contactDamage;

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
        if (other.TryGetComponent(out TwinBee player))
        {
            TakeHit(player.ContactDamage);
        }
        else if (other.TryGetComponent(out Shot shot) && CompareTag(shot.TargetTag))
        {
            TakeHit(shot.Damage);
        }
    }

    private void HandleDeath()
    {
        GameManager.Instance.AddScore(scoreValue);
        Destroy(gameObject);
    }

    private void TakeHit(int damage)
    {
        health.TakeDamage(damage);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance.PlaySfx(hitClip);
    }
}