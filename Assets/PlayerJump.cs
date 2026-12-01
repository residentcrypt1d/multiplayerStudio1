using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Transform Visual;
    [SerializeField] private float jumpSpeed = 6f;
    [SerializeField] private float gravity = 14f;

    public float Height { get; private set; }

    private float verticalSpeed;
    private Vector3 visualStartPosition;
    private HeightPlatform[] platforms;
    private HeightPlatform standingPlatform;

    private void Awake()
    {
        visualStartPosition = Visual.localPosition;
        platforms = FindObjectsByType<HeightPlatform>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void Update()
    {
        if ((Height == 0f || standingPlatform != null) &&
            GetComponent<PlayerControl>().JumpPressed)
        {
            standingPlatform = null;
            verticalSpeed = jumpSpeed;
        }
    }

    public void Step()
    {
        Vector2 footPosition = GetComponent<Rigidbody2D>().position;

        if (standingPlatform != null &&
            standingPlatform.isActiveAndEnabled &&
            standingPlatform.ContainsFoot(footPosition))
        {
            SetHeight(standingPlatform.Height);
            return;
        }

        standingPlatform = null;

        if (Height == 0f && verticalSpeed <= 0f)
            return;

        if (verticalSpeed >= 0f && verticalSpeed < gravity * Time.fixedDeltaTime)
        Debug.Log($"Fall start: Y={Height:F2}, Platforms={platforms.Length}", this);

        verticalSpeed -= gravity * Time.fixedDeltaTime;
        float nextHeight = Height + verticalSpeed * Time.fixedDeltaTime;

        if (verticalSpeed < 0f)
            standingPlatform = FindLandingPlatform(footPosition, nextHeight);

        if (standingPlatform != null)
        {
            nextHeight = standingPlatform.Height;
            verticalSpeed = 0f;
            Debug.Log($"Landed on {standingPlatform.name} at height {nextHeight}");
        }
        else if (nextHeight <= 0f)
        {
            nextHeight = 0f;
            verticalSpeed = 0f;
        }

        SetHeight(nextHeight);
    }

    private HeightPlatform FindLandingPlatform(Vector2 footPosition, float nextHeight)
    {
        HeightPlatform highest = null;

        foreach (var platform in platforms)
        {
            if (platform == null)
                continue;

            if (Height < platform.Height || nextHeight > platform.Height)
                continue;

            bool active = platform.isActiveAndEnabled;
            bool canLand = active && platform.CanLand(footPosition, Height, nextHeight);

            Debug.Log(
                $"{platform.name}: PlatformY={platform.Height}, Active={active}, " +
                $"FootXZ={footPosition}, Inside={platform.ContainsFoot(footPosition)}, " +
                $"CanLand={canLand}", platform);

            if (canLand && (highest == null || platform.Height > highest.Height))
                highest = platform;
        }

        return highest;
    }

    private void SetHeight(float nextHeight)
    {
        Height = nextHeight;
        Visual.position = Visual.parent.TransformPoint(visualStartPosition)
                        + Vector3.up * Height;
    }
}
