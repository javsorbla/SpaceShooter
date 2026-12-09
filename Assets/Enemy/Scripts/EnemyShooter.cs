using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private float firstShotDelay = 1f;

    [Header("Audio")]
    [SerializeField] private AudioClip shotClip;

    private float timer;

    private void Start()
    {
        timer = firstShotDelay;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer > 0f) return;

        timer = fireInterval;
        Fire();
    }

    private void Fire()
    {
        Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, 180f));
        AudioManager.Instance.PlaySfx(shotClip);
    }
}