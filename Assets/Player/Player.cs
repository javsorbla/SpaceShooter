using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("Inputs")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float screenPadding = 0.5f;

    private Health health;
    private Camera mainCamera;

    Vector2 rawMovement;
    bool mustShot;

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

        health.OnDied += () => GameManager.Instance.TriggerGameOver();
        health.OnDied += HandleDeath;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }

        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
        ClampToScreen();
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

    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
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
        GameManager.Instance.TriggerGameOver();
        gameObject.SetActive(false);
    }
}
