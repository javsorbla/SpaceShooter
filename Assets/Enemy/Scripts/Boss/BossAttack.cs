using UnityEngine;

[RequireComponent(typeof(Boss))]
public class BossAttack : MonoBehaviour
{
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float firstShotDelay = 2.5f;
    [SerializeField] private float shotSpreadAngle = 15f;

    [Header("Normal phase")]
    [SerializeField] private float fireInterval = 1.6f;
    [SerializeField] private int shotsPerVolley = 3;

    [Header("Enraged phase")]
    [SerializeField] private float enragedFireInterval = 0.9f;
    [SerializeField] private int enragedShotsPerVolley = 5;

    [Header("Audio")]
    [SerializeField] private AudioClip shotClip;

    private Boss boss;
    private float timer;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }

    private void Start()
    {
        timer = firstShotDelay;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer > 0f) return;

        timer = boss.IsEnraged ? enragedFireInterval : fireInterval;
        FireVolley(boss.IsEnraged ? enragedShotsPerVolley : shotsPerVolley);
    }

    private void FireVolley(int shotCount)
    {
        float firstAngle = 180f - shotSpreadAngle * (shotCount - 1) / 2f;

        for (int i = 0; i < shotCount; i++)
        {
            float angle = firstAngle + shotSpreadAngle * i;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, angle));
        }

        AudioManager.Instance.PlaySfx(shotClip);
    }
}