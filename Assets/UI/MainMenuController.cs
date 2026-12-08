using UnityEngine;

public class MainMenuController : MonoBehaviour
{

    [SerializeField] private GameObject quitButton;
    private string gameSceneName = "Game";
    
    private void Start()
    {
        quitButton.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
    }

    public void Play()
    {
        SceneTransition.Instance.LoadScene(gameSceneName);
    }

    public void Quit()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}