using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private int flashCount = 3;

    private Health health;
    private Color originalColor;
    private Coroutine flashRoutine;

    private void Awake()
    {
        health = GetComponent<Health>();
        originalColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        health.OnDamaged += Flash;
    }

    private void OnDisable()
    {
        health.OnDamaged -= Flash;
        StopFlash();
    }

    private void Flash()
    {
        StopFlash();
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private void StopFlash()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        spriteRenderer.color = originalColor;
    }

    private IEnumerator FlashRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(flashDuration);

        for (int i = 0; i < flashCount; i++)
        {
            spriteRenderer.color = flashColor;
            yield return wait;
            spriteRenderer.color = originalColor;
            yield return wait;
        }

        flashRoutine = null;
    }
}