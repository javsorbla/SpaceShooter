using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpType type;
    [SerializeField] private float duration = 8f;
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private float lifetime = 12f;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupClip;

    public PowerUpType Type => type;
    public float Duration => duration;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Player _)) return;

        AudioManager.Instance.PlaySfx(pickupClip);
        Destroy(gameObject);
    }
}