using UnityEngine;

/// <summary>
/// Controls media associated with the shared story origin.
///
/// The shared origin represents the common least-focalised narrative
/// position and therefore has a lifecycle independent from perspectival
/// viewpoints.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryOriginMediaController : MonoBehaviour
{
    [SerializeField]
    [Tooltip(
        "Media controller containing the audiovisual content " +
        "associated with the shared origin."
    )]
    private StoryViewpointMediaController mediaController;

    public bool IsActive =>
        mediaController != null &&
        mediaController.IsActive;

    private void Awake()
    {
        ResolveMediaController();
    }

    /// <summary>
    /// Starts all shared-origin media from the beginning.
    /// </summary>
    public void EnterOrigin()
    {
        ResolveMediaController();

        if (mediaController != null)
        {
            mediaController.EnterViewpoint();
        }
    }

    /// <summary>
    /// Stops and resets all shared-origin media.
    /// </summary>
    public void ExitOrigin()
    {
        ResolveMediaController();

        if (mediaController != null)
        {
            mediaController.ExitViewpoint();
        }
    }

    private void ResolveMediaController()
    {
        if (mediaController == null)
        {
            mediaController =
                GetComponent<StoryViewpointMediaController>();
        }
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        ResolveMediaController();
    }

#endif
}