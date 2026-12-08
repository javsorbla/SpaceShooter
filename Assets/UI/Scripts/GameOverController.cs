using TMPro;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private AudioClip gameOverClip;

    private string gameSceneName = "Game";
    private string mainMenuSceneName = "MainMenu";

    private void OnEnable()
    {
        GameManager.OnGameOver += Show;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= Show;
    }

    public void Restart()
    {
        SceneTransition.Instance.LoadScene(gameSceneName);
    }

    public void QuitToMenu()
    {
        SceneTransition.Instance.LoadScene(mainMenuSceneName);
    }

    private void Show()
    {
        finalScoreText.text = $"FINAL SCORE: {GameManager.Instance.Score}";
        AudioManager.Instance.PlaySfx(gameOverClip);
        panel.SetActive(true);
    }
}