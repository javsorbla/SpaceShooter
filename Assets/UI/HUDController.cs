using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    private void OnEnable()
    {
        GameManager.OnScoreChanged += UpdateScore;
        GameManager.OnGameOver += HideHUD;
        playerHealth.OnHealthChanged += UpdateLives;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= UpdateScore;
        GameManager.OnGameOver -= HideHUD;
        playerHealth.OnHealthChanged -= UpdateLives;
    }

    private void Start()
    {
        UpdateScore(GameManager.Instance.Score);
        UpdateLives(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"SCORE: {score}";
    }

    private void UpdateLives(int current, int max)
    {
        livesText.text = $"LIVES: {current}";
    }

    private void HideHUD()
    {
        scoreText.gameObject.SetActive(false);
        livesText.gameObject.SetActive(false);
    }
}