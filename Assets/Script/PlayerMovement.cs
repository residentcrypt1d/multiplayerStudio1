using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private PlayerControl playerControl;
    private Collider2D[] ownColliders;

    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
        ownColliders = GetComponentsInChildren<Collider2D>(true);
    }

    private void FixedUpdate()
    {
        IgnoreOtherPlayerCollisions();

        if (TryGetComponent<PlayerPush>(out var playerPush))
        {
            GetComponent<Rigidbody2D>().linearVelocity =
                playerPush.GetVelocity(playerControl.MoveInput, moveSpeed);
        }
        else
        {
            GetComponent<Rigidbody2D>().linearVelocity =
                playerControl.MoveInput * moveSpeed;
        }
        
        GetComponent<PlayerJump>().Step();
    }

    private void IgnoreOtherPlayerCollisions()
    {
        string otherTag;
        if (CompareTag("Player1"))
            otherTag = "Player0";
        else
            otherTag = "Player1";

        foreach (var obj in GameObject.FindGameObjectsWithTag(otherTag))
        {
            foreach (var otherCollider in obj.GetComponentsInChildren<Collider2D>())
            {
                if (!otherCollider.isActiveAndEnabled)
                    continue;

                foreach (var ownCollider in ownColliders)
                {
                    if (ownCollider != null && ownCollider.isActiveAndEnabled &&
                        !Physics2D.GetIgnoreCollision(ownCollider, otherCollider))
                    {
                        Physics2D.IgnoreCollision(ownCollider, otherCollider);
                    }
                }
            }
        }
    }
}
