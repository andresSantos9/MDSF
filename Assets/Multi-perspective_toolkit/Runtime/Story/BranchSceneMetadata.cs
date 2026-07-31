using UnityEngine;

/// <summary>
/// Identifies which story and branch are represented by a loaded Unity scene.
///
/// Place this component on a metadata GameObject inside every generated branch
/// scene. It allows the runtime navigation system to verify the active branch.
/// </summary>
[DisallowMultipleComponent]
public sealed class BranchSceneMetadata : MonoBehaviour
{
    [SerializeField]
    [Tooltip("StoryDefinition identifier associated with this scene.")]
    private string storyId;

    [SerializeField]
    [Tooltip("Branch identifier associated with this scene.")]
    private string branchId;

    public string StoryId => storyId;
    public string BranchId => branchId;

    public bool Matches(string requestedStoryId, string requestedBranchId)
    {
        return string.Equals(storyId, requestedStoryId) &&
               string.Equals(branchId, requestedBranchId);
    }

#if UNITY_EDITOR

    /// <summary>
    /// Configures this component from an Editor scene-generation tool.
    /// </summary>
    public void Configure(string newStoryId, string newBranchId)
    {
        storyId = newStoryId;
        branchId = newBranchId;
    }

#endif
}
