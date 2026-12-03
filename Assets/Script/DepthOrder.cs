using UnityEngine;

public class DepthOrder : MonoBehaviour
{

    [SerializeField] private SpriteRenderer Visual;

    private void LateUpdate()
    {
        Visual.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100f);
    }
}
