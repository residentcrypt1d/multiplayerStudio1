using System.Collections.Generic;
using UnityEngine;

// Scene-owned audio configuration. All clip assignments and volumes are editable in the Inspector.
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }
    public AudioClip JumpLight, JumpShadow, DeathLight, DeathShadow;
    public AudioClip LevelClear;
    public AudioClip ButtonSwitch, BlindsOpen, BlindsClose, ShadowChange, Teleport, Rolling, Music;
    [Range(0f, 1f)] public float EffectsVolume = .7f;
    [Range(0f, 1f)] public float RollingVolume = .4f;
    [Range(0f, 1f)] public float MusicVolume = .2f;

    private AudioSource effects, rolling, music;
    private readonly Dictionary<LightSwitch, bool> switches = new();
    private readonly Dictionary<ShadowManager, ShadowManager.ShadowDirection> shadows = new();
    private readonly Dictionary<Moveable, Vector3> carts = new();
    private float lastCartMotion = float.NegativeInfinity;
    private readonly Dictionary<PlayerControl, float> lastDeaths = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { enabled = false; return; }
        Instance = this;
        effects = Source(false);
        rolling = Source(true);
        music = Source(true);
        rolling.clip = Rolling;
        music.clip = Music;
    }

    private AudioSource Source(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f; // Equal audibility for both split-screen players.
        source.loop = loop;
        return source;
    }

    private void Start()
    {
        foreach (var item in FindObjectsByType<LightSwitch>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            switches[item] = item.SwitchOn;
        foreach (var item in FindObjectsByType<ShadowManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            shadows[item] = item.shadowDirection;
        foreach (var item in FindObjectsByType<Moveable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            carts[item] = item.transform.position;
        music.volume = MusicVolume;
        if (Music != null) music.Play();
    }

    private void LateUpdate()
    {
        effects.volume = EffectsVolume;
        rolling.volume = RollingVolume;
        music.volume = MusicVolume;
        // Snapshot keys because updating dictionary values can invalidate enumeration.
        foreach (var item in new List<LightSwitch>(switches.Keys))
        {
            if (item == null) continue;
            bool previous = switches[item];
            switches[item] = item.SwitchOn;
            if (!item.isActiveAndEnabled || previous == item.SwitchOn) continue;
            Play(ButtonSwitch);
            if (item.Cover != null) Play(item.SwitchOn ? BlindsOpen : BlindsClose);
        }
        foreach (var item in new List<ShadowManager>(shadows.Keys))
        {
            if (item == null) continue;
            var previous = shadows[item];
            shadows[item] = item.shadowDirection;
            if (item.isActiveAndEnabled && previous != item.shadowDirection) Play(ShadowChange);
        }
        foreach (var item in new List<Moveable>(carts.Keys))
        {
            if (item == null) continue;
            Vector3 position = item.transform.position;
            if (item.isActiveAndEnabled && (position - carts[item]).sqrMagnitude > .000001f)
                lastCartMotion = Time.time;
            carts[item] = position;
        }
        // Small grace period bridges frames without a physics tick, preventing loop stutter.
        bool moving = Time.timeScale > 0f && Time.time - lastCartMotion < .08f;
        if (moving && !rolling.isPlaying && Rolling != null) rolling.Play();
        else if (!moving && rolling.isPlaying) rolling.Stop();
    }

    public void Play(AudioClip clip)
    {
        if (clip != null && effects != null && isActiveAndEnabled)
        {
            effects.volume = EffectsVolume;
            effects.PlayOneShot(clip);
        }
    }

    public void PlayJump(PlayerControl player) => Play(player.CompareTag("Player1") ? JumpShadow : JumpLight);

    public void PlayLevelClear()
    {
        if (LevelClear == null || !isActiveAndEnabled) return;
        // The second key can load the next scene in this same frame.
        var sound = new GameObject("Key collected");
        DontDestroyOnLoad(sound);
        var source = sound.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        source.volume = EffectsVolume;
        source.clip = LevelClear;
        source.Play();
        Destroy(sound, LevelClear.length + .1f);
    }

    public void PlayDeath(PlayerControl player)
    {
        // An invalid spawn can respawn every frame; do not stack dozens of death sounds.
        if (lastDeaths.TryGetValue(player, out float time) && Time.time - time < .2f) return;
        lastDeaths[player] = Time.time;
        Play(player.CompareTag("Player1") ? DeathShadow : DeathLight);
    }

    private void OnDisable()
    {
        if (effects != null) effects.Stop();
        if (rolling != null) rolling.Stop();
        if (music != null) music.Stop();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
