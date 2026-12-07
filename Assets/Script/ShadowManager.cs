using UnityEngine;

public class ShadowManager : MonoBehaviour
{
    public enum ShadowDirection{
        LeftBack,
        Back,
        RightBack,
        Right,
        RightFront,
        Front,
        LeftFront,
        Left,
    }
     [SerializeField] public ShadowDirection shadowDirection;

    void Awake()
    {
        SwitchShadowDirection(ShadowDirection.Back);
    }

    public void SwitchShadowDirection(ShadowDirection updateDirection)
    {
        shadowDirection = updateDirection;
    }

    public void SwitchToNextShadow()
    {
        var caster = FindAnyObjectByType<CastShadow>();
        if (caster == null || caster.Shadow == null)
            return;

        int directionCount = (int)ShadowDirection.RightFront + 1;

        for (int step = 1; step < directionCount; step++)
        {
            int nextIndex = ((int)shadowDirection + step) % directionCount;

            if (nextIndex < caster.Shadow.Length && caster.Shadow[nextIndex] != null)
            {
                SwitchShadowDirection((ShadowDirection)nextIndex);
                return;
            }
        }
    }
}
