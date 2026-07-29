using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages per-camera renderer occlusion: hides specified objects and distance-based body mesh hiding.
/// Uses <see cref="Camera.onPreCull"/> and <see cref="Camera.onPostRender"/> callbacks.
/// </summary>
/// <remarks>
/// Attach this component alongside <see cref="CameraController"/> on the camera GameObject.
/// Configure <see cref="hideObjects"/> to hide specific GameObjects (e.g. weapon mesh).
/// Body renderers are auto-discovered from the target for distance-based occlusion.
/// </remarks>
public class CameraOcclusion : MonoBehaviour
{
    [Header("Hide Objects")]
    [Tooltip(" GameObjects whose renderers will be hidden only for this camera.")]
    public GameObject[] hideObjects;

    [Header("Distance Occlusion")]
    [Tooltip("Minimum distance at which body mesh renderers are hidden.")]
    public float hideDistance = 0.8f;

    private Camera cam;
    private Transform target;
    private readonly List<Renderer> hiddenRenderers = new List<Renderer>();
    private readonly List<Renderer> bodyRenderers = new List<Renderer>();
    private bool hiddenState;

    /// <summary>
    /// Initializes the camera reference and subscribes to render callbacks.
    /// </summary>
    /// <param name="camera">The Camera component to associate with.</param>
    /// <param name="targetTransform">The target transform for distance-based occlusion.</param>
    public void Initialize(Camera camera, Transform targetTransform)
    {
        cam = camera;
        target = targetTransform;

        CollectHiddenRenderers();
        CollectBodyRenderers();

        Camera.onPreCull += OnCameraPreCull;
        Camera.onPostRender += OnCameraPostRender;
    }

    /// <summary>
    /// Updates the target reference (e.g. after target recovery).
    /// </summary>
    /// <param name="newTarget">The new target transform.</param>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        bodyRenderers.Clear();
        CollectBodyRenderers();
    }

    private void CollectHiddenRenderers()
    {
        if (hideObjects == null)
            return;

        for (int i = 0; i < hideObjects.Length; i++)
        {
            GameObject go = hideObjects[i];
            if (go == null) continue;
            Renderer[] rr = go.GetComponentsInChildren<Renderer>(true);
            for (int j = 0; j < rr.Length; j++)
            {
                if (rr[j] != null && !hiddenRenderers.Contains(rr[j]))
                    hiddenRenderers.Add(rr[j]);
            }
        }

        if (hiddenRenderers.Count == 0 && target != null)
        {
            CollectFaceRenderers();
        }

        if (hiddenRenderers.Count > 0)
            Debug.Log("[CameraOcclusion] Hidden renderers collected: " + hiddenRenderers.Count);
    }

    private void CollectFaceRenderers()
    {
        Transform face = target.Find("Face");
        if (face == null)
        {
            foreach (Transform t in target)
            {
                if (t.name == "Face") { face = t; break; }
            }
        }

        if (face != null)
        {
            Renderer[] rr = face.GetComponentsInChildren<Renderer>(true);
            for (int j = 0; j < rr.Length; j++)
            {
                if (rr[j] != null && !hiddenRenderers.Contains(rr[j]))
                    hiddenRenderers.Add(rr[j]);
            }
            Debug.Log("[CameraOcclusion] Face renderers found: " + rr.Length);
        }
    }

    private void CollectBodyRenderers()
    {
        if (target == null)
            return;

        SkinnedMeshRenderer[] skinned = target.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        for (int i = 0; i < skinned.Length; i++)
        {
            if (skinned[i] != null && !hiddenRenderers.Contains(skinned[i]) && !bodyRenderers.Contains(skinned[i]))
                bodyRenderers.Add(skinned[i]);
        }

        MeshRenderer[] meshRenderers = target.GetComponentsInChildren<MeshRenderer>(true);
        for (int i = 0; i < meshRenderers.Length; i++)
        {
            if (meshRenderers[i] != null && !hiddenRenderers.Contains(meshRenderers[i]) && !bodyRenderers.Contains(meshRenderers[i]))
                bodyRenderers.Add(meshRenderers[i]);
        }

        if (bodyRenderers.Count > 0)
            Debug.Log("[CameraOcclusion] Body renderers found for distance hiding: " + bodyRenderers.Count);
    }

    private void OnCameraPreCull(Camera c)
    {
        if (c != cam)
            return;

        if (hiddenRenderers.Count > 0)
            SetRenderersEnabled(hiddenRenderers, false);

        if (bodyRenderers.Count > 0 && target != null)
        {
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance < hideDistance)
                SetRenderersEnabled(bodyRenderers, false);
        }
    }

    private void OnCameraPostRender(Camera c)
    {
        if (c != cam)
            return;

        if (hiddenRenderers.Count > 0)
            SetRenderersEnabled(hiddenRenderers, true);

        if (bodyRenderers.Count > 0)
            SetRenderersEnabled(bodyRenderers, true);
    }

    private void SetRenderersEnabled(List<Renderer> renderers, bool enabled)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] != null)
                renderers[i].enabled = enabled;
        }
    }

    private void OnDestroy()
    {
        Camera.onPreCull -= OnCameraPreCull;
        Camera.onPostRender -= OnCameraPostRender;
        SetRenderersEnabled(hiddenRenderers, true);
    }
}
