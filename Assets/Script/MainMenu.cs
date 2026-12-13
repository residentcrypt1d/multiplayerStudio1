using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lightIdle, shadowIdle;
    [SerializeField] private Image lightImage, shadowImage;
    [SerializeField] private Button startButton;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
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
}
