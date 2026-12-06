using UnityEngine;

public class ShadowSwitcher : MonoBehaviour
{
    [SerializeField] private ShadowManager shadowManager;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player0"))
        {
            shadowManager.SwitchShadowDirection(ShadowManager.ShadowDirection.RightBack);
        }
    }
}
