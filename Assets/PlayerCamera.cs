using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerCamera : MonoBehaviour
{
    public enum playerCamera
    {
        Player0Camera,
        Player1Camera,
    }

    public playerCamera cameraType;

    private List<Renderer> hidden = new();

    private void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += HideOtherPlayer;
        RenderPipelineManager.endCameraRendering += FinishRendering;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= HideOtherPlayer;
        RenderPipelineManager.endCameraRendering -= FinishRendering;
        Restore();
    }

   private void HideOtherPlayer(ScriptableRenderContext context, Camera camera)
    {
        if (camera.gameObject != gameObject) return;

        string otherTag = cameraType == playerCamera.Player0Camera
            ? "Player1"
            : "Player0";

        foreach (var obj in GameObject.FindGameObjectsWithTag(otherTag))
        {
            foreach (var renderer in obj.GetComponentsInChildren<Renderer>())
            {
                if (renderer.forceRenderingOff) continue;

                renderer.forceRenderingOff = true;
                hidden.Add(renderer);
            }
        }
    }

    private void FinishRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera.gameObject == gameObject) Restore();
    }

    private void Restore()
    {
        foreach (var renderer in hidden)
        {
            if (renderer != null) renderer.forceRenderingOff = false;
        }

        hidden.Clear();
    }
}
