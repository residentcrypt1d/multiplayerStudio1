using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Collider2D LightGoal;
    public Collider2D ShadowGoal;
    [SerializeField] private string nextSceneName = "";
    [SerializeField] private GameObject lightEmpty, lightFilled, shadowEmpty, shadowFilled;
    public bool CanExit { get; set; } = true;

    private List<Collider2D> overlaps = new();
    private bool lightWasReady, shadowWasReady;

    public void ResetLevel()
    {
        if (!isActiveAndEnabled) return;
        enabled = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void Update()
    {
        bool lightReady = HasPlayer(LightGoal, "Player0");
        bool shadowReady = HasPlayer(ShadowGoal, "Player1");
        if ((lightReady && !lightWasReady) || (shadowReady && !shadowWasReady))
            GameAudio.Instance?.PlayLevelClear();
        lightWasReady = lightReady;
        shadowWasReady = shadowReady;
        ShowKey(lightEmpty, lightFilled, lightReady);
        ShowKey(shadowEmpty, shadowFilled, shadowReady);

        if (CanExit && lightReady && shadowReady && !string.IsNullOrEmpty(nextSceneName))
        {
            enabled = false;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private static void ShowKey(GameObject empty, GameObject filled, bool ready)
    {
        if (empty != null && empty.activeSelf == ready) empty.SetActive(!ready);
        if (filled != null && filled.activeSelf != ready) filled.SetActive(ready);
    }

    private bool HasPlayer(Collider2D goal, string playerTag)
    {
        if (goal == null || !goal.isActiveAndEnabled)
            return false;
        goal.Overlap(ContactFilter2D.noFilter, overlaps);

        foreach (var other in overlaps)
        {
            var player = other.GetComponentInParent<PlayerControl>();
            if (player != null && player.CompareTag(playerTag))
                return true;
        }

        return false;
    }
}
