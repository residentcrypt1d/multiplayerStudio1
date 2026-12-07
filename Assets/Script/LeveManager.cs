using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Collider2D LightGoal;
    public Collider2D ShadowGoal;

    private List<Collider2D> overlaps = new();

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || !other.CompareTag("Player0"))
            return;

        if (HasPlayer(LightGoal, "Player0") && HasPlayer(ShadowGoal, "Player1"))
        {
            enabled = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private bool HasPlayer(Collider2D goal, string playerTag)
    {
        goal.Overlap(ContactFilter2D.noFilter, overlaps);

        foreach (var other in overlaps)
        {
            if (other.CompareTag(playerTag))
                return true;
        }

        return false;
    }
}
