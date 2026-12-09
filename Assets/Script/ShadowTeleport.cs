using System.Collections.Generic;
using UnityEngine;

// A pair of shadow areas. Uses the existing Shadow player's interaction action (N).
public class ShadowTeleport : MonoBehaviour
{
    public Collider2D FirstArea;
    public Collider2D SecondArea;
    public GameObject Hint;
    private PlayerControl shadowPlayer;
    private readonly List<Collider2D> overlaps = new();

    private void Update()
    {
        if (shadowPlayer == null)
            foreach (var candidate in FindObjectsByType<PlayerControl>(FindObjectsSortMode.None))
                if (candidate.CompareTag("Player1")) { shadowPlayer = candidate; break; }
        bool ready = GetDestination(shadowPlayer) != null;
        if (Hint != null)
        {
            Hint.SetActive(ready);
            if (ready) Hint.transform.position = shadowPlayer.transform.position + Vector3.up * 1.4f;
        }
        if (ready && shadowPlayer.InteractPressed) TryTeleport(shadowPlayer);
    }

    private Collider2D GetDestination(PlayerControl player)
    {
        if (!isActiveAndEnabled || player == null || !player.CompareTag("Player1") ||
            FirstArea == null || SecondArea == null ||
            !FirstArea.isActiveAndEnabled || !SecondArea.isActiveAndEnabled) return null;
        if (player.TryGetComponent<PlayerJump>(out var jump) && jump.Height > 0f) return null;
        var feet = player.GetComponent<Collider2D>();
        if (feet == null) return null;
        if (FirstArea.OverlapPoint(feet.bounds.center)) return SecondArea;
        if (SecondArea.OverlapPoint(feet.bounds.center)) return FirstArea;
        return null;
    }

    public bool TryTeleport(PlayerControl player)
    {
        var destination = GetDestination(player);
        if (destination == null) return false;
        var body = player.GetComponent<Rigidbody2D>();
        var feet = player.GetComponent<Collider2D>();
        if (body == null || feet == null) return false;
        Vector2 oldPosition = body.position;
        Vector2 centerOffset = (Vector2)feet.bounds.center - body.position;
        body.position = (Vector2)destination.bounds.center - centerOffset;
        Physics2D.SyncTransforms();
        feet.Overlap(new ContactFilter2D { useTriggers = true }, overlaps);
        bool inShadow = false;
        foreach (var hit in overlaps)
        {
            if (hit.attachedRigidbody == body) continue;
            if (hit.isTrigger && hit.CompareTag("Shadow")) inShadow = true;
            bool solid = !hit.isTrigger && hit.GetComponentInParent<PlayerControl>() == null &&
                         feet.Distance(hit).isOverlapped;
            if (hit.CompareTag("Light") || solid)
            {
                body.position = oldPosition;
                Physics2D.SyncTransforms();
                return false;
            }
        }
        if (!inShadow)
        {
            body.position = oldPosition;
            Physics2D.SyncTransforms();
            return false;
        }
        body.linearVelocity = Vector2.zero;
        if (GameAudio.Instance != null) GameAudio.Instance.Play(GameAudio.Instance.Teleport);
        return true;
    }

    private void OnDisable()
    {
        if (Hint != null) Hint.SetActive(false);
    }
}
