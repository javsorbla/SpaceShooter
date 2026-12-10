using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        GameManager.OnScoreChanged += UpdateScore;
        GameManager.OnGameOver += HideHUD;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= UpdateScore;
        GameManager.OnGameOver -= HideHUD;
    }

    private void Start()
    {
        UpdateScore(GameManager.Instance.Score);
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"SCORE: {score}";
    }

    private void HideHUD()
    {
        content.SetActive(false);
    }
}