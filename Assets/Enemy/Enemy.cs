using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifetime = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        Destroy(gameObject);
    }
}
