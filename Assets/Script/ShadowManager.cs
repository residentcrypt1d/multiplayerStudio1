using UnityEngine;

public class ShadowManager : MonoBehaviour
{
    public enum ShadowDirection{
        LeftBack,
        Back,
        RightBack,
        LeftFront,
        Front,
        RightFront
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

}
