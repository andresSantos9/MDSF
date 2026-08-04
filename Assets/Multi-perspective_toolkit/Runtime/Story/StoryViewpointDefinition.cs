using System;
using UnityEngine;

/// <summary>
/// Stores the narrative metadata of one viewpoint inside a story branch.
///
/// The spatial position and rotation are defined by a StoryViewpoint component
/// inside the branch scene. This class only stores reusable narrative and UI
/// metadata.
/// </summary>
[Serializable]
public sealed class StoryViewpointDefinition
{
    [SerializeField]
    [Tooltip("Stable identifier used to match this definition with a StoryViewpoint in the branch scene.")]
    private string viewpointId;

    [SerializeField]
    [Tooltip("Human-readable title displayed in the story menu.")]
    private string displayTitle;

    [SerializeField]
    [TextArea(2, 6)]
    [Tooltip("Narrative description of this viewpoint.")]
    private string description;

    [SerializeField]
    [Tooltip("Thumbnail displayed by the radial-menu button for this viewpoint.")]
    private Sprite thumbnail;

    /// <summary>
    /// Stable identifier used by the navigation system.
    /// </summary>
    public string ViewpointId => viewpointId;

    /// <summary>
    /// Title displayed below the viewpoint thumbnail.
    /// </summary>
    public string DisplayTitle => displayTitle;

    /// <summary>
    /// Narrative description of the viewpoint.
    /// </summary>
    public string Description => description;

    /// <summary>
    /// Thumbnail displayed by the viewpoint menu button.
    /// </summary>
    public Sprite Thumbnail => thumbnail;
}
