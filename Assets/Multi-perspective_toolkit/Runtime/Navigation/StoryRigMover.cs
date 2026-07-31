using UnityEngine;

/// <summary>
/// Moves a camera rig or XR Origin to a StoryViewpoint.
///
/// Assign Rig Root to the object that must be translated and rotated.
/// Assign Head Transform to the tracked camera when using XR. The mover
/// compensates for the current local head offset so the camera itself reaches
/// the viewpoint position.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryRigMover : MonoBehaviour
{
    [Header("Rig References")]

    [SerializeField]
    [Tooltip(
        "Root object moved by the navigation system. In XR this should be " +
        "the XR Origin. For a standard camera it can be the camera transform."
    )]
    private Transform rigRoot;

    [SerializeField]
    [Tooltip(
        "Optional tracked camera or head transform. When assigned, the mover " +
        "compensates for its current offset inside the rig."
    )]
    private Transform headTransform;

    [Header("Rotation")]

    [SerializeField]
    [Tooltip(
        "When enabled, only yaw is applied to the rig. This is recommended " +
        "for standing and room-scale XR."
    )]
    private bool yawOnly = true;

    public Transform RigRoot => rigRoot;
    public Transform HeadTransform => headTransform;

    public bool IsConfigured => rigRoot != null;

    /// <summary>
    /// Moves the configured rig so that the user reaches the target transform.
    /// </summary>
    public bool MoveTo(Transform target)
    {
        if (target == null)
        {
            Debug.LogError(
                "Cannot move the story rig because the target is null.",
                this
            );

            return false;
        }

        if (rigRoot == null)
        {
            Debug.LogError(
                "StoryRigMover has no Rig Root assigned.",
                this
            );

            return false;
        }

        Quaternion targetRotation = yawOnly
            ? Quaternion.Euler(0f, target.eulerAngles.y, 0f)
            : target.rotation;

        if (headTransform == null || headTransform == rigRoot)
        {
            rigRoot.SetPositionAndRotation(
                target.position,
                targetRotation
            );

            return true;
        }

        RotateRigAroundHead(targetRotation);

        Vector3 positionOffset =
            headTransform.position - rigRoot.position;

        rigRoot.position =
            target.position - positionOffset;

        return true;
    }

    private void RotateRigAroundHead(Quaternion desiredHeadRotation)
    {
        Quaternion currentHeadRotation = yawOnly
            ? Quaternion.Euler(0f, headTransform.eulerAngles.y, 0f)
            : headTransform.rotation;

        Quaternion rotationDelta =
            desiredHeadRotation *
            Quaternion.Inverse(currentHeadRotation);

        Vector3 headPositionBeforeRotation =
            headTransform.position;

        rigRoot.rotation =
            rotationDelta * rigRoot.rotation;

        Vector3 headPositionAfterRotation =
            headTransform.position;

        rigRoot.position +=
            headPositionBeforeRotation -
            headPositionAfterRotation;
    }

#if UNITY_EDITOR

    /// <summary>
    /// Configures references from an Editor authoring tool.
    /// </summary>
    public void Configure(
        Transform newRigRoot,
        Transform newHeadTransform)
    {
        rigRoot = newRigRoot;
        headTransform = newHeadTransform;
    }

#endif
}
