using System.Collections.Generic;
using UnityEngine;

public class PlayerPush : MonoBehaviour
{
    private List<RaycastHit2D> hits = new();

    public Vector2 GetVelocity(Vector2 input, float moveSpeed)
    {
        if (input == Vector2.zero || !GetComponent<PlayerControl>().InteractHeld)
            return input * moveSpeed;

        Vector2 direction;
        if (Mathf.Abs(input.x) >= Mathf.Abs(input.y))
            direction = Vector2.right * Mathf.Sign(input.x);
        else
            direction = Vector2.up * Mathf.Sign(input.y);

        var body = GetComponent<Rigidbody2D>();
        var filter = new ContactFilter2D { useTriggers = false };
        float distance = moveSpeed * 0.5f * Time.fixedDeltaTime;

        body.Cast(direction, filter, hits, distance + 0.02f);

        RaycastHit2D closest = default;
        foreach (var hit in hits)
        {
            if (Vector2.Dot(hit.normal, direction) < -0.5f &&
                (closest.collider == null || hit.distance < closest.distance))
            {
                closest = hit;
            }
        }

        var shelf = closest.collider;
        if (shelf == null || !shelf.CompareTag("Moveable") || shelf.attachedRigidbody == null)
            return input * moveSpeed;

<<<<<<< Updated upstream
=======
        // Handle-only carts cannot be pushed from their other sides.
        //var moveable = shelf.GetComponentInParent<Moveable>();
        //if (moveable != null && moveable.HandleArea != null)
        //    return input * moveSpeed;

>>>>>>> Stashed changes
        shelf.Cast(direction, filter, hits, distance);

        foreach (var hit in hits)
        {
            if (hit.collider.attachedRigidbody != body &&
                Vector2.Dot(hit.normal, direction) < -0.5f)
            {
                return Vector2.zero;
            }
        }

        shelf.transform.position += (Vector3)(direction * distance);
        Physics2D.SyncTransforms();

        return direction * (moveSpeed * 0.5f);
    }
}
