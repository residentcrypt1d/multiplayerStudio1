using System;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public GameObject[]Light;
    public bool SwitchOn;
    public GameObject Cover;
    public GameObject Lamp;
    public Sprite LampOpen;
    public GameObject Hint;
    private PlayerControl playerControl;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var enteringPlayer = collision.GetComponentInParent<PlayerControl>();

        if (enteringPlayer == null)
            return;

        playerControl = enteringPlayer;

        if (Hint != null)
            Hint.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (playerControl == null ||
            collision.GetComponentInParent<PlayerControl>() != playerControl)
            return;

        playerControl = null;

        if (Hint != null)
            Hint.SetActive(false);
    }

    void Update()
    {
        if (playerControl != null)
        {
            if (playerControl.InteractPressed)
            {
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
    }
}

