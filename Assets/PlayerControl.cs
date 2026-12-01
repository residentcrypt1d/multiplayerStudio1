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
    
    private void Awake()
    {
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
    
    private void Update()
    {
        MoveInput = move.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        MoveInput = Vector2.zero;
    }
}
