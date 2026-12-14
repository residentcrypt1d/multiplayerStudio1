using UnityEngine;
using UnityEngine.UI;

public class LevelHints : MonoBehaviour
{
    private enum Goal { SwitchOn, SwitchOff, Move, MoveIntoArea, ShadowLands, SwitchOnOnce, ChangeShadowOnce }

    [System.Serializable]
    private class Step
    {
        public PlayerCamera.playerCamera screen;
        public Goal goal;
        [Tooltip("Position, rotate and scale the hand sprite in the Scene view.")]
        public Transform target;
        public LightSwitch trigger;
        public ShadowManager shadowManager;
        [System.NonSerialized] public ShadowManager.ShadowDirection initialDirection;
        public Collider2D area;
        public Collider2D movable;
        [System.NonSerialized] public Vector3 start;
        [System.NonSerialized] public bool completed;

        public bool Done(Collider2D feet, PlayerJump jump)
        {
            switch (goal)
            {
                case Goal.ChangeShadowOnce:
                    completed |= shadowManager != null && shadowManager.shadowDirection != initialDirection;
                    return completed;
                case Goal.SwitchOn: return trigger.SwitchOn;
                case Goal.SwitchOnOnce:
                    // Closing the curtain later must not restart the opening step.
                    completed |= trigger.SwitchOn;
                    return completed;
                case Goal.SwitchOff: return !trigger.SwitchOn;
                case Goal.Move:
                    completed |= (movable.transform.position - start).sqrMagnitude > .0001f;
                    return completed;
                case Goal.MoveIntoArea:
                    return area.OverlapPoint(movable.bounds.center);
                case Goal.ShadowLands:
                    if (feet != null && jump.Height == 0 && area.OverlapPoint(feet.bounds.center))
                        completed = true;
                    return completed;
                default: return false;
            }
        }
    }

    [SerializeField, Min(0)] private float hintDelay = 20f;
    [SerializeField] private Button lightButton, shadowButton;
    [SerializeField] private Step[] steps;
    private Vector3 restingPosition;
    private Collider2D shadowFeet;
    private PlayerJump shadowJump;
    private Step current;
    private float started, pointingSince;

    private void Awake()
    {
        foreach (var step in steps)
            if (step.target != null) step.target.gameObject.SetActive(false);
    }

    private void Start()
    {
        foreach (var player in FindObjectsByType<PlayerControl>(FindObjectsSortMode.None))
            if (player.CompareTag("Player1"))
            {
                shadowFeet = player.GetComponent<Collider2D>();
                shadowJump = player.GetComponent<PlayerJump>();
            }
        foreach (var step in steps)
        {
            if (step.shadowManager != null) step.initialDirection = step.shadowManager.shadowDirection;
            if (step.movable != null) step.start = step.movable.transform.position;
        }
        lightButton.onClick.AddListener(Point);
        shadowButton.onClick.AddListener(Point);
        HideAll();
    }

    private void Point()
    {
        if (current == null || current.target == null) return;
        if (!current.target.gameObject.activeSelf)
            restingPosition = current.target.localPosition;
        pointingSince = Time.time;
        current.target.gameObject.SetActive(true);
    }

    private void HideAll()
    {
        lightButton.gameObject.SetActive(false);
        shadowButton.gameObject.SetActive(false);
        if (current == null || current.target == null || !current.target.gameObject.activeSelf) return;
        current.target.localPosition = restingPosition;
        current.target.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        Step next = null;
        foreach (var step in steps)
        {
            if (step.Done(shadowFeet, shadowJump)) continue;
            next = step;
            break;
        }
        if (next != current)
        {
            HideAll();
            current = next;
            started = Time.time;
        }
        if (current == null || Time.time - started < hintDelay) return;

        bool right = current.screen == PlayerCamera.playerCamera.Player1Camera;
        var button = right ? shadowButton : lightButton;
        if (!button.gameObject.activeSelf) button.gameObject.SetActive(true);
        var hand = current.target;
        if (hand == null || !hand.gameObject.activeSelf) return;
        // The authored pose is the contact point. Retract along the sprite's own finger axis.
        float tap = .1f * (1f + Mathf.Cos((Time.time - pointingSince) * 9f));
        hand.localPosition = restingPosition - hand.localRotation * Vector3.up * (hand.localScale.y * tap);
    }
}
