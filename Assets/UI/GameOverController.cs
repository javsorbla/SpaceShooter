using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text finalScoreText;

    private void OnEnable()
    {
        GameManager.OnGameOver += Show;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= Show;
    }

    private void Show()
    {
        finalScoreText.text = $"FINAL SCORE: {GameManager.Instance.Score}";
        panel.SetActive(true);
    }

    // Asignar al OnClick del RestartButton
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}