using UnityEngine;

public class ShadowSwitch : MonoBehaviour
{
    [SerializeField] private ShadowManager shadowManager;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player0") ||collision.CompareTag("Player1"))
        {
            shadowManager.SwitchShadowDirection(ShadowManager.ShadowDirection.RightBack);
        }
    }
}
