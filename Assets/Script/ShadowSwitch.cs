using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ShadowSwitch : MonoBehaviour
{
    [SerializeField] private ShadowManager shadowManager;
    public GameObject Hint;
    public GameObject Nob;
    private PlayerControl playerControl;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player0") ||collision.CompareTag("Player1"))
        {
            Hint.SetActive(true);
            playerControl = collision.GetComponent<PlayerControl>();
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player0") ||collision.CompareTag("Player1"))
        {
            Hint.SetActive(false);
            playerControl = null;
        }
    }

    void Update()
    {
        if (playerControl != null )
        {
            if (playerControl.InteractPressed)
            {
            shadowManager.SwitchToNextShadow();
            } 
        }
        
    }
}
