using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lightIdle, shadowIdle;
    [SerializeField] private Image lightImage, shadowImage;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
    }

    private void LateUpdate()
    {
        // Existing Idle clips animate SpriteRenderer.sprite. Keep the menu on one scaled Canvas.
        lightImage.sprite = lightIdle.sprite;
        shadowImage.sprite = shadowIdle.sprite;
    }

    private void StartGame()
    {
        if (!startButton.interactable) return;
        startButton.interactable = false;
        SceneManager.LoadScene("Tutorial");
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
