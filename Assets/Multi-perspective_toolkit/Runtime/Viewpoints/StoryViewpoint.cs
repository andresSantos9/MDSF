using UnityEngine;

/// <summary>
/// Defines a spatial observation point inside a branch scene.
///
/// The GameObject Transform determines the position and orientation used by
/// the navigation system. The viewpoint ID must match a
/// StoryViewpointDefinition stored in the corresponding StoryBranch.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryViewpoint : MonoBehaviour
{
    [Header("Viewpoint Identity")]

    [SerializeField]
    [Tooltip(
        "Stable identifier used to match this scene object with a " +
        "StoryViewpointDefinition in the StoryDefinition asset."
    )]
    private string viewpointId;

    [Header("Navigation")]

    [SerializeField]
    [Tooltip(
        "Optional explicit target used for navigation. When empty, this " +
        "GameObject's Transform is used."
    )]
    private Transform navigationTarget;

    /// <summary>
    /// Stable identifier of this spatial viewpoint.
    /// </summary>
    public string ViewpointId => viewpointId;

    /// <summary>
    /// Transform that represents the final navigation position and rotation.
    /// </summary>
    public Transform NavigationTarget =>
        navigationTarget != null
            ? navigationTarget
            : transform;

    /// <summary>
    /// Indicates whether the viewpoint has a non-empty identifier.
    /// </summary>
    public bool HasValidId =>
        !string.IsNullOrWhiteSpace(viewpointId);

    /// <summary>
    /// Checks whether this viewpoint matches the requested identifier.
    /// </summary>
    public bool Matches(string requestedViewpointId)
    {
        return !string.IsNullOrWhiteSpace(requestedViewpointId) &&
               string.Equals(
                   viewpointId,
                   requestedViewpointId,
                   System.StringComparison.Ordinal
               );
    }

#if UNITY_EDITOR

    /// <summary>
    /// Configures the viewpoint ID from an Editor authoring or generation tool.
    /// </summary>
    public void SetViewpointId(string newViewpointId)
    {
        viewpointId = newViewpointId;
    }

    private void OnValidate()
    {
        if (navigationTarget == transform)
        {
            navigationTarget = null;
        }
    }

    private void OnDrawGizmos()
    {
        Transform target = NavigationTarget;

        if (target == null)
        {
            return;
        }

        const float sphereRadius = 0.12f;
        const float forwardLength = 0.65f;
        const float arrowHeadLength = 0.18f;

        Gizmos.DrawWireSphere(target.position, sphereRadius);

        Vector3 forwardEnd =
            target.position + target.forward * forwardLength;

        Gizmos.DrawLine(target.position, forwardEnd);

        Vector3 arrowLeft =
            forwardEnd -
            target.forward * arrowHeadLength -
            target.right * arrowHeadLength;

        Vector3 arrowRight =
            forwardEnd -
            target.forward * arrowHeadLength +
            target.right * arrowHeadLength;

        Gizmos.DrawLine(forwardEnd, arrowLeft);
        Gizmos.DrawLine(forwardEnd, arrowRight);
    }

#endif
}
