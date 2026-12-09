using UnityEngine;

public class ZigzagMovement : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 2.5f;
    [SerializeField] private float amplitude = 2f;
    [SerializeField] private float frequency = 3f;

    private float startX;
    private float elapsed;

    private void Start()
    {
        startX = transform.position.x;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        Vector3 position = transform.position;
        position.y -= fallSpeed * Time.deltaTime;
        position.x = startX + Mathf.Sin(elapsed * frequency) * amplitude;
        transform.position = position;
    }
}