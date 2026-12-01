using UnityEngine;

public class HeightPlatform : MonoBehaviour
{
    public float Height;

    public bool CanLand(Vector2 footPosition, float previousY, float nextY)
    {
        if (nextY >= previousY)
            return false;

        if (previousY < Height || nextY > Height)
            return false;

        return GetComponent<BoxCollider2D>().OverlapPoint(footPosition);
    }

    public bool ContainsFoot(Vector2 footPosition)
    {
        //return GetComponent<BoxCollider2D>().OverlapPoint(footPosition);
        return true;
    }
}
