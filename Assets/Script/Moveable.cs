using System.Collections.Generic;
using UnityEngine;

public class Moveable : MonoBehaviour
{
   public GameObject Hint;
   [Tooltip("Optional: only this handle area can start a pull. Leave empty for the original push behavior.")]
   public Collider2D HandleArea;
   [SerializeField] private AudioClip grabSound, releaseSound;
   private bool holdingHandle;
   public static readonly HashSet<Moveable> HandleTargets = new();
   private PlayerControl lightPlayer;

   private void OnEnable()
   {
       HandleTargets.Add(this);
   }

   private void OnDisable()
   {
       HandleTargets.Remove(this);
       holdingHandle = false;
       if (HandleArea != null && Hint != null) Hint.SetActive(false);
   }

   public bool CanPull(PlayerControl player)
   {
       if (!isActiveAndEnabled || HandleArea == null || !HandleArea.isActiveAndEnabled ||
           player == null || !player.CompareTag("Player0")) return false;
       if (player.TryGetComponent<PlayerJump>(out var jump) && jump.Height > 0f) return false;
       return player.TryGetComponent<Collider2D>(out var feet) && HandleArea.OverlapPoint(feet.bounds.center);
   }

   private void Update()
   {
       if (HandleArea == null) return;
       if (lightPlayer == null)
       {
           foreach (var candidate in FindObjectsByType<PlayerControl>(FindObjectsSortMode.None))
               if (candidate.CompareTag("Player0")) { lightPlayer = candidate; break; }
       }
       bool canPull = CanPull(lightPlayer);
       if (Hint != null) Hint.SetActive(canPull);
       bool holding = canPull && lightPlayer.InteractHeld;
       if (holding != holdingHandle)
       {
           holdingHandle = holding;
           GameAudio.Instance?.Play(holding ? grabSound : releaseSound);
       }
   }

private void OnCollisionEnter2D(Collision2D collision)
    {
        if (HandleArea == null && Hint != null && collision.gameObject.CompareTag("Player0"))
        {
            Hint.SetActive(true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (HandleArea == null && Hint != null && collision.gameObject.CompareTag("Player0"))
        {
            Hint.SetActive(false);
        }
    }
}
