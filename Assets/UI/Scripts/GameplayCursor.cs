using UnityEngine;

public class GameplayCursor : MonoBehaviour
{
    private void OnEnable()
    {
        GameManager.OnPauseChanged += HandlePauseChanged;
        GameManager.OnGameOver += ShowCursor;

        Cursor.visible = false;
    }

    private void OnDisable()
    {
        GameManager.OnPauseChanged -= HandlePauseChanged;
        GameManager.OnGameOver -= ShowCursor;

        Cursor.visible = true;
    }

    private void HandlePauseChanged(bool isPaused)
    {
        Cursor.visible = isPaused;
    }

    private void ShowCursor()
    {
        Cursor.visible = true;
    }
}