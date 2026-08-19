using UnityEngine;

/// <summary>
/// Defines the navigation target of the shared story origin.
///
/// The shared origin is not a perspectival viewpoint. This component marks
/// the position and orientation where the story rig should be placed when
/// navigating to the common least-focalised origin.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryOriginAnchor : MonoBehaviour
{
    [SerializeField]
    [Tooltip(
        "Optional transform used as the actual navigation target. " +
        "When empty, this GameObject's Transform is used."
    )]
    private Transform navigationTarget;

    /// <summary>
    /// Transform used by the navigation system when entering the origin.
    /// </summary>
    public Transform NavigationTarget =>
        navigationTarget != null
            ? navigationTarget
            : transform;

#if UNITY_EDITOR

    private void OnValidate()
    {
        if (navigationTarget == transform)
        {
            navigationTarget = null;
        }
    }

#endif

    private void OnDrawGizmos()
    {
        Transform target = NavigationTarget;

        if (target == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(
            target.position,
            0.15f
        );

        Gizmos.DrawLine(
            target.position,
            target.position + target.forward * 0.5f
        );
    }
}