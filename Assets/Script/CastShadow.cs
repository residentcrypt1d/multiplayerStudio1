using UnityEngine;

public class CastShadow : MonoBehaviour
{
    public GameObject[] Shadow;
    [SerializeField] private ShadowManager shadowManager;

    void Update()
    {
        
        if (shadowManager == null || Shadow == null)
            return;

        int activeIndex = (int)shadowManager.shadowDirection;

        if (activeIndex < 0 || activeIndex >= Shadow.Length || Shadow[activeIndex] == null)
            return;

        for (int i = 0; i < Shadow.Length; i++)
        {
            if (Shadow[i] != null)
                Shadow[i].SetActive(i == activeIndex);
        }
    }
}

