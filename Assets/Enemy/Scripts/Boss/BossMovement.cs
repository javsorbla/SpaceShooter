using UnityEngine;

[RequireComponent(typeof(Boss))]
public class BossMovement : MonoBehaviour
{
    [SerializeField] private float entrySpeed = 3f;
    [SerializeField] private float hoverY = 3f;
    [SerializeField] private float sideAmplitude = 5f;
    [SerializeField] private float sideSpeed = 1.2f;
    [SerializeField] private float enragedSpeedMultiplier = 1.6f;

    private Boss boss;
    private float centerX;
    private float swayTime;
    private bool hasEntered;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }

    private void Start()
    {
        centerX = transform.position.x;
    }

    private void Update()
    {
        if (hasEntered)
        {
            Sway();
        }
        else
        {
            Enter();
        }
    }

    private void Enter()
    {
        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(position.y, hoverY, entrySpeed * Time.deltaTime);
        transform.position = position;

        hasEntered = Mathf.Approximately(position.y, hoverY);
    }

    private void Sway()
    {
        float speed = boss.IsEnraged ? sideSpeed * enragedSpeedMultiplier : sideSpeed;
        swayTime += speed * Time.deltaTime;

        Vector3 position = transform.position;
        position.x = centerX + Mathf.Sin(swayTime) * sideAmplitude;
        transform.position = position;
    }
}