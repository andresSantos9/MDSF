using System;
using UnityEngine;

/// <summary>
/// Stores narrative metadata for one viewpoint inside a branch scene.
///
/// This class intentionally does not store position or rotation. The matching
/// StoryViewpoint component inside the Unity scene provides the spatial
/// Transform used by the navigation system.
/// </summary>
[Serializable]
public sealed class StoryViewpointDefinition
{
    [SerializeField]
    [Tooltip(
        "Stable identifier. It must match the ID of a StoryViewpoint " +
        "component inside the associated branch scene."
    )]
    private string viewpointId;

    [SerializeField]
    [Tooltip("Title displayed in the story navigation interface.")]
    private string displayTitle;

    [SerializeField]
    [TextArea(2, 6)]
    [Tooltip("Narrative description of this viewpoint.")]
    private string description;

    public string ViewpointId => viewpointId;
    public string DisplayTitle => displayTitle;
    public string Description => description;

    public bool HasValidId =>
        !string.IsNullOrWhiteSpace(viewpointId);
}
