using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    public GameObject Visual;

    private void LateUpdate()
    {
        Vector2 input = GetComponent<PlayerControl>().MoveInput;

        if (input.x < 0f)
            Visual.GetComponent<SpriteRenderer>().flipX = !CompareTag("Player1");
        else if (input.x > 0f)
            Visual.GetComponent<SpriteRenderer>().flipX = CompareTag("Player1");

        Visual.GetComponent<Animator>().SetBool("Move", input.sqrMagnitude > 0f);

        if (GetComponent<PlayerControl>().JumpPressed)
            Visual.GetComponent<Animator>().SetTrigger("Jump");
    }
}
