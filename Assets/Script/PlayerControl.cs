using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    private enum Player { Player0, Player1 }
    [SerializeField] private Player player;

    private InputAction move;
    public Vector2 MoveInput { get; private set; }
    private InputAction jump;
    public bool JumpPressed => jump.WasPressedThisFrame();
    private InputAction interact;
    public bool InteractHeld => interact.IsPressed();
    public bool InteractPressed => interact.WasPressedThisFrame();

[SerializeField] private Vector2 SpawnPoint;
[SerializeField] private Collider2D shadowCheckpoint;
private bool checkpointReached;

private void Awake()
{
    SpawnPoint = GetComponent<Rigidbody2D>().position;
    if (player == Player.Player1)
    {
        move = InputSystem.actions.FindAction("Local Player/Player1Move", true);
        jump = InputSystem.actions.FindAction("Local Player/Player1Jump", true);
        interact = InputSystem.actions.FindAction("Local Player/Player1Interact", true);
    }
    else
    {
        move = InputSystem.actions.FindAction("Local Player/Player0Move", true);
        jump = InputSystem.actions.FindAction("Local Player/Player0Jump", true);
        interact = InputSystem.actions.FindAction("Local Player/Player0Interact", true);
    }
}

private int shadowContacts;
private List<Collider2D> areaContacts = new();

private void LateUpdate()
{
    CheckShadow();
}

public void CheckShadow()
{
    if (Time.inFixedTimeStep || GetComponent<PlayerJump>().Height > 0f)
        return;

    GetComponent<Collider2D>().Overlap(
        new ContactFilter2D { useTriggers = true }, areaContacts);

    shadowContacts = 0;
    bool inLight = false;

    foreach (Collider2D area in areaContacts)
    {
        if (area.CompareTag("Shadow"))
            shadowContacts++;
        else if (area.CompareTag("Light"))
            inLight = true;
    }

    bool inShadow = shadowContacts > 0 && !inLight;
    if (player == Player.Player1 && inShadow && !checkpointReached &&
        shadowCheckpoint != null && areaContacts.Contains(shadowCheckpoint))
        checkpointReached = true;

    if ((player == Player.Player0 && inShadow) ||
        (player == Player.Player1 && !inShadow))
    {
        Respawn();
    }
}

private void Respawn()
{
    GameAudio.Instance?.PlayDeath(this);
    var body = GetComponent<Rigidbody2D>();
    body.position = RespawnPosition(body);
    body.linearVelocity = Vector2.zero;
}

private Vector2 RespawnPosition(Rigidbody2D body)
{
    if (!checkpointReached || shadowCheckpoint == null || !shadowCheckpoint.isActiveAndEnabled)
        return SpawnPoint;

    // The speaker can be lit again after the checkpoint was reached.
    var feet = GetComponent<Collider2D>().bounds;
    Vector2 center = shadowCheckpoint.bounds.center;
    Physics2D.OverlapBox(center, feet.size, 0f,
        new ContactFilter2D { useTriggers = true }, areaContacts);
    bool safe = false;
    foreach (var area in areaContacts)
    {
        if (area.attachedRigidbody == body) continue;
        if (area.CompareTag("Light")) return SpawnPoint;
        if (area.CompareTag("Shadow")) safe = true;
    }
    return safe ? center - ((Vector2)feet.center - body.position) : SpawnPoint;
}

private void Update()
{
    MoveInput = move.ReadValue<Vector2>();
}

private void OnDisable()
{
    MoveInput = Vector2.zero;
}
}
