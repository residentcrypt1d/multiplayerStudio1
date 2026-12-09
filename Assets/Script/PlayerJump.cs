using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Transform Visual;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private float gravity;

    public float Height { get; private set; }
    private float verticalSpeed;
    private Vector3 visualStartPosition;

    private void Awake()
    {
        visualStartPosition = Visual.localPosition;
    }

    private void Update()
    {
        if (Height == 0f && GetComponent<PlayerControl>().JumpPressed)
        {
            verticalSpeed = jumpSpeed;
            GameAudio.Instance?.PlayJump(GetComponent<PlayerControl>());
        }
    }

    public void Step()
    {
        if (Height == 0f && verticalSpeed <= 0f)
            return;

        verticalSpeed -= gravity * Time.fixedDeltaTime;
        Height = Mathf.Max(0f, Height + verticalSpeed * Time.fixedDeltaTime);

        if (Height == 0f)
        {
            verticalSpeed = 0f;
            GetComponent<PlayerControl>().CheckShadow();
        }

        Visual.position = Visual.parent.TransformPoint(visualStartPosition)
                        + Vector3.up * Height;
    }
}
