using System.Collections;
using TMPro;
using UnityEngine;

public class WaveBanner : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float displayTime = 2f;

    private Coroutine showRoutine;

    private void OnEnable()
    {
        WaveManager.OnWaveStarted += ShowWaveStarted;
        WaveManager.OnWaveCleared += ShowWaveCleared;
        content.SetActive(false);
    }

    private void OnDisable()
    {
        WaveManager.OnWaveStarted -= ShowWaveStarted;
        WaveManager.OnWaveCleared -= ShowWaveCleared;
    }

    private void ShowWaveStarted(int wave)
    {
        Show($"WAVE {wave}");
    }

    private void ShowWaveCleared(int wave)
    {
        Show($"WAVE {wave} CLEARED");
    }

    private void Show(string message)
    {
        if (showRoutine != null)
        {
            StopCoroutine(showRoutine);
        }

        text.text = message;
        showRoutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        content.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        content.SetActive(false);
        showRoutine = null;
    }
}