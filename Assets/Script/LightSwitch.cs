using System;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public GameObject[]Light;
    public bool SwitchOn;
    public GameObject Cover;
    public GameObject Lamp;
    public Sprite LampOpen;
    public GameObject Hint;
    [Header("Optional interaction settings (Level 2)")]
    public string RequiredPlayerTag = "";
    public bool ActivateOnStep;
    public bool OneShot;
    public bool ApplyInitialState;
    public GameObject[] ActiveWhenOff = Array.Empty<GameObject>();
    public Sprite LampClosed;
    public bool TintLamp;
    public Color LampOnColor = Color.white;
    public Color LampOffColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    private PlayerControl playerControl;
    private readonly HashSet<Collider2D> contacts = new();
    private bool used;

    private void Start()
    {
        if (ApplyInitialState) ApplyState();
        if (Hint != null) Hint.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var enteringPlayer = collision.GetComponentInParent<PlayerControl>();

        if (!CanUse(enteringPlayer))
            return;

        contacts.Add(collision);
        playerControl = enteringPlayer;

        if (Hint != null && !ActivateOnStep && !(OneShot && used))
            Hint.SetActive(true);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!ActivateOnStep) return;
        TryActivate(collision.GetComponentInParent<PlayerControl>());
    }

    private bool CanUse(PlayerControl player)
    {
        return player != null && (string.IsNullOrEmpty(RequiredPlayerTag) || player.CompareTag(RequiredPlayerTag));
    }

    public bool TryActivate(PlayerControl player)
    {
        if (!isActiveAndEnabled || !CanUse(player) || (OneShot && used)) return false;
        if ((ActivateOnStep || !string.IsNullOrEmpty(RequiredPlayerTag)) &&
            player.TryGetComponent<PlayerJump>(out var jump) && jump.Height > 0f) return false;
        used = true;
        SwitchOn = !SwitchOn;
        ApplyState();
        if (OneShot && Hint != null) Hint.SetActive(false);
        return true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (playerControl == null ||
            collision.GetComponentInParent<PlayerControl>() != playerControl)
            return;

        contacts.Remove(collision);
        if (contacts.Count > 0) return;
        playerControl = null;

        if (Hint != null)
            Hint.SetActive(false);
    }

    void Update()
    {
        if (!ActivateOnStep && playerControl != null && playerControl.InteractPressed)
            TryActivate(playerControl);
    }

    private void ApplyState()
    {
        if (Cover != null && Cover.TryGetComponent<Animator>(out var animator))
            animator.SetBool("Open", SwitchOn);
        if (Lamp != null && Lamp.TryGetComponent<SpriteRenderer>(out var renderer))
        {
            // With no closed sprite configured, preserve the original Level 1 behavior.
            var sprite = !SwitchOn && LampClosed != null ? LampClosed : LampOpen;
            if (sprite != null) renderer.sprite = sprite;
            if (TintLamp) renderer.color = SwitchOn ? LampOnColor : LampOffColor;
        }
        if (Light != null)
            foreach (var light in Light) if (light != null) light.SetActive(SwitchOn);
        if (ActiveWhenOff != null)
            foreach (var obj in ActiveWhenOff) if (obj != null) obj.SetActive(!SwitchOn);
        Physics2D.SyncTransforms();
    }

    private void OnDisable()
    {
        contacts.Clear();
        playerControl = null;
        if (Hint != null) Hint.SetActive(false);
    }
}

