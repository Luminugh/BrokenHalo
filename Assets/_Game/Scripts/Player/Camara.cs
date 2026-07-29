using UnityEngine;

/// <summary>
/// Legacy camera wrapper for backward compatibility with existing scene references.
/// Delegates all behavior to <see cref="CameraController"/>.
/// </summary>
/// <remarks>
/// This class exists only to prevent missing script errors in scenes that reference "Camara".
/// New code should use <see cref="CameraController"/> directly.
/// </remarks>
[RequireComponent(typeof(CameraController))]
public class Camara : MonoBehaviour
{
    private CameraController controller;

    /// <summary>
    /// Gets the underlying <see cref="CameraController"/> component.
    /// </summary>
    public CameraController Controller
    {
        get
        {
            if (controller == null)
                controller = GetComponent<CameraController>();
            return controller;
        }
    }

    /// <summary>
    /// Gets or sets the mouse sensitivity. Delegates to <see cref="CameraController.Sensitivity"/>.
    /// </summary>
    public float sensitivity
    {
        get => Controller.Sensitivity;
        set => Controller.Sensitivity = value;
    }

    /// <summary>
    /// Gets or sets the follow target. Delegates to <see cref="CameraController.Target"/>.
    /// </summary>
    public Transform target
    {
        get => Controller.Target;
        set { }
    }

    /// <summary>
    /// Safely loses the current target. Delegates to <see cref="CameraController.LoseTarget"/>.
    /// </summary>
    public void LoseTarget()
    {
        Controller.LoseTarget();
    }

    /// <summary>
    /// Attempts to recover the player target. Delegates to <see cref="CameraController.TryRecoverTarget"/>.
    /// </summary>
    /// <returns><see langword="true"/> if the target was recovered; otherwise, <see langword="false"/>.</returns>
    public bool TryRecoverTarget()
    {
        return Controller.TryRecoverTarget();
    }
}
