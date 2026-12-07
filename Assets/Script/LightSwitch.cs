using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public GameObject[]Light;
    public bool SwitchOn;
    public GameObject Cover;
    public GameObject Lamp;
    public Sprite LampOpen;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player0") && !collision.CompareTag("Player1"))
            return;

        SwitchOn = !SwitchOn;

        if (Cover != null)
            Cover.GetComponent<Animator>().SetBool("Open", SwitchOn);

        if (Lamp != null)
            Lamp.GetComponent<SpriteRenderer>().sprite = LampOpen;
    
        foreach (GameObject light in Light)
        {
            if (light != null)
                light.SetActive(SwitchOn);
        }
    }
}
