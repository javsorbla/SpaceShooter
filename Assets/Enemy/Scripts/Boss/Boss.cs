using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class Boss : MonoBehaviour
{
    [SerializeField] private int scoreValue = 2000;
    [SerializeField] private int contactDamage = 1;
    [SerializeField, Range(0f, 1f)] private float enrageThreshold = 0.5f;

    [Header("Rewards")]
    [SerializeField] private GameObject[] rewardPrefabs;

    [Header("Audio")]
    [SerializeField] private AudioClip enrageClip;
    [SerializeField] private AudioClip deathClip;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    public static event Action<Health> OnSpawned;
    public static event Action OnDefeated;

    public int ContactDamage => contactDamage;
    public bool IsEnraged { get; private set; }

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnHealthChanged += HandleHealthChanged;
        health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnHealthChanged -= HandleHealthChanged;
        health.OnDied -= HandleDeath;
    }

    private void Start()
    {
        OnSpawned?.Invoke(health);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            health.TakeDamage(player.ContactDamage);
        }
        else if (other.TryGetComponent(out Shot shot) && CompareTag(shot.TargetTag))
        {
            health.TakeDamage(shot.Damage);
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        if (IsEnraged || current <= 0) return;
        if (current > max * enrageThreshold) return;

        IsEnraged = true;
        AudioManager.Instance.PlaySfx(enrageClip);
    }

    private void HandleDeath()
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance.PlaySfx(deathClip);
        GameManager.Instance.AddScore(scoreValue);
        DropReward();

        OnDefeated?.Invoke();
        Destroy(gameObject);
    }

    private void DropReward()
    {
        if (rewardPrefabs.Length == 0) return;

        GameObject prefab = rewardPrefabs[UnityEngine.Random.Range(0, rewardPrefabs.Length)];
        Instantiate(prefab, transform.position, Quaternion.identity);
    }
}