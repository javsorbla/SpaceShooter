using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField] private InputActionReference pause;
    [SerializeField] private GameObject pausePanel;

    private string mainMenuSceneName = "MainMenu";

    private void OnEnable()
    {
        pause.action.Enable();
        pause.action.performed += OnPausePerformed;
        GameManager.OnPauseChanged += HandlePauseChanged;
    }

    private void OnDisable()
    {
        pause.action.performed -= OnPausePerformed;
        pause.action.Disable();
        GameManager.OnPauseChanged -= HandlePauseChanged;
    }

    public void Resume()
    {
        GameManager.Instance.SetPaused(false);
    }

    public void QuitToMenu()
    {
        SceneTransition.Instance.LoadScene(mainMenuSceneName);
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        GameManager.Instance.SetPaused(!GameManager.Instance.IsPaused);
    }

    private void HandlePauseChanged(bool isPaused)
    {
        pausePanel.SetActive(isPaused);
    }
}