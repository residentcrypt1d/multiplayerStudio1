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

        var control = GetComponent<PlayerControl>();
        foreach (var target in Moveable.HandleTargets)
            if (target != null && target.CanPull(control))
                return Pull(target, direction, moveSpeed * 0.5f);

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

        // Handle-only carts cannot be pushed from their other sides.
        //var moveable = shelf.GetComponentInParent<Moveable>();
        //if (moveable != null && moveable.HandleArea != null)
        //    return input * moveSpeed;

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

    private Vector2 Pull(Moveable target, Vector2 direction, float speed)
    {
        var body = GetComponent<Rigidbody2D>();
        var cart = target.GetComponent<Rigidbody2D>();
        if (cart == null) return Vector2.zero;
        float distance = speed * Time.fixedDeltaTime;
        var filter = new ContactFilter2D { useTriggers = false };
        if (Blocked(body, cart, direction, distance, filter) ||
            Blocked(cart, body, direction, distance, filter)) return Vector2.zero;

        // Move both by the same step: the player's existing movement system applies its velocity.
        cart.position += direction * distance;
        Physics2D.SyncTransforms();
        return direction * speed;
    }

    private bool Blocked(Rigidbody2D moving, Rigidbody2D partner, Vector2 direction,
        float distance, ContactFilter2D filter)
    {
        moving.Cast(direction, filter, hits, distance + 0.02f);
        foreach (var hit in hits)
        {
            if (hit.collider.attachedRigidbody == moving || hit.collider.attachedRigidbody == partner) continue;
            // PlayerMovement already makes the two players pass through one another.
            if (hit.collider.GetComponentInParent<PlayerControl>() is PlayerControl other && other.CompareTag("Player1")) continue;
            if (Vector2.Dot(hit.normal, direction) < -0.5f) return true;
        }
        return false;
    }
}
