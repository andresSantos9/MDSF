using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Defines the complete structure of a multiperspective immersive story.
///
/// A story contains multiple branches. Each branch represents one perspective
/// or stakeholder and references one Unity scene. Viewpoint definitions inside
/// the branch contain narrative metadata only; their spatial transforms live
/// inside the associated branch scene.
/// </summary>
[CreateAssetMenu(
    fileName = "NewStoryDefinition",
    menuName = "Immersive Storytelling/Story Definition",
    order = 0
)]
public sealed class StoryDefinition : ScriptableObject
{
    [Header("Story Information")]

    [SerializeField]
    [Tooltip("Stable identifier used internally by the application.")]
    private string storyId;

    [SerializeField]
    [Tooltip("Human-readable title of the immersive story.")]
    private string storyTitle;

    [SerializeField]
    [TextArea(2, 6)]
    [Tooltip("General description of the immersive story.")]
    private string description;

    [Header("Shared Origin")]

    [SerializeField]
    [Tooltip("Common least-focalised narrative origin shared by all perspectives.")]
    private StoryOriginDefinition sharedOrigin =
        new StoryOriginDefinition();

    [Header("Story Structure")]

    [SerializeField]
    [Tooltip(
        "Perspectives, stakeholders or thematic interpretations included " +
        "in this story."
    )]
    private List<StoryBranch> branches = new List<StoryBranch>();

    public string StoryId => storyId;
    public string StoryTitle => storyTitle;
    public string Description => description;
    public IReadOnlyList<StoryBranch> Branches => branches;

    public int BranchCount => branches != null ? branches.Count : 0;

    /// <summary>
    /// Shared least-focalised origin of the story.
    /// </summary>
    public StoryOriginDefinition SharedOrigin =>
        sharedOrigin;

    /// <summary>
    /// Returns the total number of viewpoint definitions in the story.
    /// </summary>
    public int GetTotalViewpointCount()
    {
        if (branches == null)
        {
            return 0;
        }

        int total = 0;

        foreach (StoryBranch branch in branches)
        {
            if (branch != null)
            {
                total += branch.ViewpointCount;
            }
        }

        return total;
    }

    /// <summary>
    /// Returns a branch by list index, or null when the index is invalid.
    /// </summary>
    public StoryBranch GetBranch(int branchIndex)
    {
        if (branches == null ||
            branchIndex < 0 ||
            branchIndex >= branches.Count)
        {
            return null;
        }

        return branches[branchIndex];
    }

    /// <summary>
    /// Finds a branch by its stable identifier.
    /// </summary>
    public bool TryGetBranch(
        string requestedBranchId,
        out StoryBranch result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(requestedBranchId) ||
            branches == null)
        {
            return false;
        }

        foreach (StoryBranch branch in branches)
        {
            if (branch == null)
            {
                continue;
            }

            if (string.Equals(
                branch.BranchId,
                requestedBranchId,
                StringComparison.Ordinal))
            {
                result = branch;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds a viewpoint definition using its branch and viewpoint IDs.
    /// </summary>
    public bool TryGetViewpoint(
        string requestedBranchId,
        string requestedViewpointId,
        out StoryBranch branchResult,
        out StoryViewpointDefinition viewpointResult)
    {
        branchResult = null;
        viewpointResult = null;

        if (!TryGetBranch(requestedBranchId, out StoryBranch branch))
        {
            return false;
        }

        if (!branch.TryGetViewpoint(
                requestedViewpointId,
                out StoryViewpointDefinition viewpoint))
        {
            return false;
        }

        branchResult = branch;
        viewpointResult = viewpoint;
        return true;
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        EditorApplication.delayCall -= SynchronizeScenePathsDelayed;
        EditorApplication.delayCall += SynchronizeScenePathsDelayed;
    }

    private void SynchronizeScenePathsDelayed()
    {
        if (this == null)
        {
            return;
        }

        if (SynchronizeScenePaths())
        {
            EditorUtility.SetDirty(this);
        }
    }

    /// <summary>
    /// Synchronizes every branch SceneAsset with its runtime-safe path.
    /// </summary>
    public bool SynchronizeScenePaths()
    {
        bool changed = false;

        if (sharedOrigin != null)
        {
            changed |= sharedOrigin.SynchronizeScenePath();
        }

        if (branches == null)
        {
            return changed;
        }

        foreach (StoryBranch branch in branches)
        {
            if (branch != null)
            {
                changed |= branch.SynchronizeScenePath();
            }
        }

    return changed;
}

#endif
}
