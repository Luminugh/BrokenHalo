using UnityEngine;

/// <summary>
/// Third-person camera controller. Handles rotation, offset, cursor lock, and crouch adjustment.
/// Coordinates with <see cref="CameraTargetFinder"/> for target management and
/// <see cref="CameraOcclusion"/> for renderer visibility.
/// </summary>
/// <remarks>
/// This is the main camera component. It reads mouse input for rotation,
/// maintains a fixed offset from the target, and adjusts height for crouching.
/// Replaces the legacy <c>Camara</c> class.
/// </remarks>
public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    [Tooltip("Auto-discovered if empty. Finds the player target.")]
    private CameraTargetFinder targetFinder;

    [SerializeField]
    [Tooltip("Auto-discovered if empty. Manages renderer occlusion.")]
    private CameraOcclusion occlusion;

    [Header("Rotation")]
    [SerializeField]
    [Tooltip("Mouse sensitivity for camera rotation.")]
    private float sensitivity = 2f;

    private float yaw;
    private float pitch;
    private Vector3 cameraOffset;
    private float initialTargetYaw;
    private float initialCameraPitch;
    private bool offsetCalculated;
    private Camera cam;

    /// <summary>
    /// Gets or sets the mouse sensitivity.
    /// </summary>
    public float Sensitivity
    {
        get => sensitivity;
        set => sensitivity = value;
    }

    /// <summary>
    /// Gets the current follow target transform.
    /// </summary>
    public Transform Target => targetFinder != null ? targetFinder.Target : null;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = gameObject.AddComponent<Camera>();
            Debug.Log("[CameraController] Camera component added.");
        }

        try { gameObject.tag = "MainCamera"; } catch { }

        DisableOtherCameras();

        if (targetFinder == null)
            targetFinder = GetComponent<CameraTargetFinder>();
        if (targetFinder == null)
            targetFinder = gameObject.AddComponent<CameraTargetFinder>();

        if (occlusion == null)
            occlusion = GetComponent<CameraOcclusion>();
        if (occlusion == null)
            occlusion = gameObject.AddComponent<CameraOcclusion>();

        targetFinder.DiscoverTarget();
        occlusion.Initialize(cam, Target);

        CalculateInitialOffset();
    }

    private void Update()
    {
        HandleCursorToggle();
        ReadMouseInput();
    }

    private void LateUpdate()
    {
        if (targetFinder == null)
            return;

        targetFinder.RestoreTargetIfEnemy();
        targetFinder.RecoverIfLost();

        if (Target != null && offsetCalculated)
        {
            ApplyCameraPosition();
        }
        else if (Target == null)
        {
            transform.eulerAngles = new Vector3(-pitch, yaw, 0f);
        }
    }

    /// <summary>
    /// Safely loses the current target (e.g. when the player dies).
    /// </summary>
    public void LoseTarget()
    {
        if (targetFinder != null)
            targetFinder.LoseTarget();
    }

    /// <summary>
    /// Attempts to recover the player target.
    /// </summary>
    /// <returns><see langword="true"/> if the target was recovered; otherwise, <see langword="false"/>.</returns>
    public bool TryRecoverTarget()
    {
        if (targetFinder != null)
        {
            bool recovered = targetFinder.TryRecoverTarget();
            if (recovered && occlusion != null)
                occlusion.SetTarget(Target);
            return recovered;
        }
        return false;
    }

    private void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    private void ReadMouseInput()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * sensitivity;
        pitch += mouseY * sensitivity;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
    }

    private void ApplyCameraPosition()
    {
        Transform targetTransform = Target;

        float absoluteYaw = initialTargetYaw + yaw;
        targetTransform.rotation = Quaternion.Euler(0f, absoluteYaw, 0f);

        Vector3 rotatedOffset = Quaternion.Euler(0f, absoluteYaw, 0f) * cameraOffset;

        PlayerMovement pm = targetFinder.PlayerMovementScript;
        if (pm != null && pm.IsCrouching)
        {
            rotatedOffset.y -= pm.CrouchCameraHeight;
        }

        transform.position = targetTransform.position + rotatedOffset;

        float localPitch = -pitch;
        Vector3 localEuler = transform.localEulerAngles;
        localEuler.x = localPitch;
        localEuler.y = 0f;
        localEuler.z = 0f;
        transform.localEulerAngles = localEuler;
    }

    private void CalculateInitialOffset()
    {
        if (Target != null)
        {
            cameraOffset = transform.position - Target.position;
            initialTargetYaw = Target.eulerAngles.y;
            initialCameraPitch = transform.eulerAngles.x;
            offsetCalculated = true;
            Debug.Log("[CameraController] Offset calculated: " + cameraOffset);
        }
    }

    private void DisableOtherCameras()
    {
        Camera[] all = Camera.allCameras;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != cam)
            {
                all[i].enabled = false;
            }
        }
    }
}
