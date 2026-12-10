using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;

    private float tileHeight;
    private Vector3 startPosition;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        tileHeight = spriteRenderer.sprite.bounds.size.y;
        startPosition = transform.position;
    }

    private void Update()
    {
        float offset = Mathf.Repeat(Time.time * speed, tileHeight);
        transform.position = startPosition + Vector3.down * offset;
    }
}