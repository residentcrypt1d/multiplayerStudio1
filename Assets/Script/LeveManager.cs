using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Collider2D LightGoal;
    public Collider2D ShadowGoal;
    [SerializeField] private string nextSceneName = "";

    private List<Collider2D> overlaps = new();

    private void Update()
    {
        if (string.IsNullOrEmpty(nextSceneName))
            return;

        if (HasPlayer(LightGoal, "Player0") && HasPlayer(ShadowGoal, "Player1"))
        {
            enabled = false;
            SceneManager.LoadScene(nextSceneName);
        }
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
