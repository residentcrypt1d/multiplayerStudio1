using UnityEngine;

[DefaultExecutionOrder(100)]
public class TutorialGuide : MonoBehaviour
{
    public LightSwitch MiddleSwitch;
    public LightSwitch LampSwitch;
    public LevelManager Exit;
    public GameObject CeilingLightArea;
    public GameObject LampShadow;
    private PlayerControl lightPlayer, shadowPlayer;
    private Rigidbody2D lightBody, shadowBody;
    private Vector2 lightStart, shadowStart;
    [SerializeField] private GameObject lightMoveHint;
    [SerializeField] private GameObject shadowMoveHint;
    [SerializeField] private GameObject shadowJumpHint;
    [SerializeField] private Moveable laundryBasket;
    [SerializeField] private GameObject pushHint;
    private bool lightMoved, shadowMoved, jumpLesson, jumped;
    private bool wasAirborne;
    private bool pushHintShown;
    private Vector3 basketStart;
    private void Start()
    {
        foreach (var player in FindObjectsByType<PlayerControl>(FindObjectsSortMode.None))
        {
            if (player.CompareTag("Player0")) lightPlayer = player;
            if (player.CompareTag("Player1")) shadowPlayer = player;
        }
        lightBody = lightPlayer.GetComponent<Rigidbody2D>();
        shadowBody = shadowPlayer.GetComponent<Rigidbody2D>();
        lightStart = lightBody.position;
        shadowStart = shadowBody.position;
        lightMoveHint.SetActive(true);
        shadowMoveHint.SetActive(true);
        shadowJumpHint.SetActive(false);
        if (pushHint != null) pushHint.SetActive(false);
        if (Exit != null) Exit.CanExit = false;
    }

    // Run after LightSwitch.Update, before PlayerControl checks safe ground in LateUpdate.
    private void Update()
    {
        if (MiddleSwitch != null && CeilingLightArea != null)
            CeilingLightArea.SetActive(!MiddleSwitch.SwitchOn);
        if (LampSwitch != null && LampShadow != null)
            LampShadow.SetActive(!LampSwitch.SwitchOn);
    }

    private void LateUpdate()
    {
        if (lightMoved && pushHint != null && !pushHintShown)
        {
            bool touching = laundryBasket != null && laundryBasket.Hint != null &&
                            laundryBasket.Hint.activeInHierarchy;
            if (touching && !pushHint.activeSelf)
            {
                basketStart = laundryBasket.transform.position;
                pushHint.SetActive(true);
            }
            if (pushHint.activeSelf && (!touching || laundryBasket.transform.position != basketStart))
            {
                pushHint.SetActive(false);
                pushHintShown = true;
            }
        }
        if (lightBody == null || shadowBody == null) return;
        if (!lightMoved && lightPlayer.MoveInput.sqrMagnitude > 0 && Vector2.Distance(lightStart, lightBody.position) > .03f)
        { lightMoved = true; lightMoveHint.SetActive(false); }
        if (!shadowMoved && shadowPlayer.MoveInput.sqrMagnitude > 0 && Vector2.Distance(shadowStart, shadowBody.position) > .03f)
        { shadowMoved = true; shadowMoveHint.SetActive(false); }
        bool airborne = shadowPlayer.GetComponent<PlayerJump>().Height > 0;
        if (!jumpLesson && MiddleSwitch != null && MiddleSwitch.SwitchOn)
        { jumpLesson = true; shadowJumpHint.SetActive(true); }
        if (jumpLesson && !jumped && airborne && !wasAirborne)
        { jumped = true; shadowJumpHint.SetActive(false); }
        wasAirborne = airborne;
        if (Exit != null && MiddleSwitch != null && LampSwitch != null)
            Exit.CanExit = MiddleSwitch.SwitchOn && LampSwitch.SwitchOn;
    }
}
