using UnityEngine;

public class Moveable : MonoBehaviour
{
   public GameObject Hint;

private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player0"))
        {
            Hint.SetActive(true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player0"))
        {
            Hint.SetActive(false);
        }
    }
}
