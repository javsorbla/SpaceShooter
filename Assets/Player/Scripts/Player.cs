using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float tripleShotAngle = 15f;

    [Header("Inputs")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float screenPadding = 0.5f;

    [Header("Combat")]
    [SerializeField] private int contactDamage = 1; // damage inflicted to enemy on contact
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    [Header("Power-ups")]
    [SerializeField] private Shield shield;
    [SerializeField] private TripleShot tripleShot;
    [SerializeField] private int lifeHealAmount = 1;
    [SerializeField] private int fullHealthBonusScore = 500;

    [Header("Audio")]
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip hitClip;

    [Header("Effects")]
    [SerializeField] private GameObject deathEffectPrefab;

    public int ContactDamage => contactDamage;

    private Health health;
    private Camera mainCamera;
    private Vector2 rawMovement;
    private bool mustShot;
    private float invulnerableUntil;

    private bool IsInvulnerable => Time.time < invulnerableUntil;

    private void Awake()
    {
        health = GetComponent<Health>();
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;

        health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.performed -= OnMove;
        move.action.started -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;

        health.OnDied -= HandleDeath;
    }

    private void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Fire();
        }

        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
        ClampToScreen();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            TakeHit(enemy.ContactDamage);
        }
        else if (other.TryGetComponent(out Boss boss))
        {
            TakeHit(boss.ContactDamage);
        }
        else if (other.TryGetComponent(out Shot enemyShot) && CompareTag(enemyShot.TargetTag))
        {
            TakeHit(enemyShot.Damage);
        }
        else if (other.TryGetComponent(out PowerUp powerUp))
        {
            Collect(powerUp);
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.IsPaused) return;

        mustShot = true;
    }

    private void Fire()
    {
        SpawnShot(0f);

        if (tripleShot.IsActive)
        {
            SpawnShot(tripleShotAngle);
            SpawnShot(-tripleShotAngle);
        }

        AudioManager.Instance.PlaySfx(shotClip);
    }

    private void SpawnShot(float angle)
    {
        Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, angle));
    }

    private void TakeHit(int damage)
    {
        if (IsInvulnerable) return;

        invulnerableUntil = Time.time + invulnerabilityDuration;

        if (shield.IsActive)
        {
            shield.Absorb();
            return;
        }

        health.TakeDamage(damage);
        AudioManager.Instance.PlaySfx(hitClip);
    }

    private void Collect(PowerUp powerUp)
    {
        switch (powerUp.Type)
        {
            case PowerUpType.Life:
                CollectLife();
                break;
            case PowerUpType.Shield:
                shield.Activate(powerUp.Duration);
                break;
            case PowerUpType.TripleShot:
                tripleShot.Activate(powerUp.Duration);
                break;
        }
    }

    private void CollectLife()
    {
        if (health.CurrentHealth < health.MaxHealth)
        {
            health.Heal(lifeHealAmount);
        }
        else
        {
            GameManager.Instance.AddScore(fullHealthBonusScore);
        }
    }

    private void ClampToScreen()
    {
        Vector3 min = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, 0));

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + screenPadding, max.x - screenPadding);
        pos.y = Mathf.Clamp(pos.y, min.y + screenPadding, max.y - screenPadding);
        transform.position = pos;
    }

    private void HandleDeath()
    {
        Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        GameManager.Instance.TriggerGameOver();
        gameObject.SetActive(false);
    }
}