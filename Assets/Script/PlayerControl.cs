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

    [SerializeField] private Vector2 SpawnPoint;
    
    private void Awake()
    {
        SpawnPoint = GetComponent<Rigidbody2D>().position;
        if (player == Player.Player1)
        {
            move = InputSystem.actions.FindAction("Local Player/Player1Move", true);
            jump = InputSystem.actions.FindAction("Local Player/Player1Jump", true);
        }
        else
        {
            move = InputSystem.actions.FindAction("Local Player/Player0Move", true);
            jump = InputSystem.actions.FindAction("Local Player/Player0Jump", true);
        }
    }

    private int shadowContacts;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Shadow"))
            return;

        shadowContacts++;
        CheckShadow();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Shadow"))
            return;

        shadowContacts = Mathf.Max(0, shadowContacts - 1);
        CheckShadow();
    }

    public void CheckShadow()
    {
        if (GetComponent<PlayerJump>().Height > 0f)
            return;

        if ((player == Player.Player0 && shadowContacts > 0) ||
            (player == Player.Player1 && shadowContacts == 0))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        GetComponent<Rigidbody2D>().position = SpawnPoint;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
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
