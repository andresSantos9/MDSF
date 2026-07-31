using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Represents one perspective, stakeholder or thematic interpretation.
///
/// Each branch references exactly one Unity scene. Its viewpoint definitions
/// describe the available narrative observation points, while the actual
/// position and rotation of those viewpoints are authored inside the scene.
/// </summary>
[Serializable]
public sealed class StoryBranch
{
    [Header("Branch Information")]

    [SerializeField]
    [Tooltip("Stable identifier used internally for this branch.")]
    private string branchId;

    [SerializeField]
    [Tooltip("Human-readable title of the represented perspective.")]
    private string branchTitle;

    [SerializeField]
    [TextArea(2, 5)]
    [Tooltip("Description of the perspective represented by this branch.")]
    private string description;

    [Header("Branch Scene")]

#if UNITY_EDITOR

    [SerializeField]
    [Tooltip("Unity scene containing the environment for this branch.")]
    private SceneAsset sceneAsset;

#endif

    [SerializeField]
    [HideInInspector]
    private string scenePath;

    [Header("Viewpoints")]

    [SerializeField]
    [Tooltip(
        "Narrative metadata for the spatial viewpoints available inside " +
        "this branch scene. Position and rotation are defined in the scene."
    )]
    private List<StoryViewpointDefinition> viewpoints =
        new List<StoryViewpointDefinition>();

    public string BranchId => branchId;
    public string BranchTitle => branchTitle;
    public string Description => description;
    public string ScenePath => scenePath;

    public IReadOnlyList<StoryViewpointDefinition> Viewpoints => viewpoints;

    public int ViewpointCount =>
        viewpoints != null ? viewpoints.Count : 0;

    public bool HasSceneReference =>
        !string.IsNullOrWhiteSpace(scenePath);

#if UNITY_EDITOR

    public SceneAsset SceneAsset => sceneAsset;

#endif

    /// <summary>
    /// Returns a viewpoint definition by index.
    /// </summary>
    public StoryViewpointDefinition GetViewpoint(int viewpointIndex)
    {
        if (viewpoints == null ||
            viewpointIndex < 0 ||
            viewpointIndex >= viewpoints.Count)
        {
            return null;
        }

        return viewpoints[viewpointIndex];
    }

    /// <summary>
    /// Finds a viewpoint definition by its stable identifier.
    /// </summary>
    public bool TryGetViewpoint(
        string requestedViewpointId,
        out StoryViewpointDefinition result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(requestedViewpointId) ||
            viewpoints == null)
        {
            return false;
        }

        foreach (StoryViewpointDefinition viewpoint in viewpoints)
        {
            if (viewpoint == null)
            {
                continue;
            }

            if (string.Equals(
                viewpoint.ViewpointId,
                requestedViewpointId,
                StringComparison.Ordinal))
            {
                result = viewpoint;
                return true;
            }
        }

        return false;
    }

#if UNITY_EDITOR

    /// <summary>
    /// Copies the selected SceneAsset path into the runtime-safe scenePath.
    /// </summary>
    public bool SynchronizeScenePath()
    {
        string updatedPath = sceneAsset != null
            ? AssetDatabase.GetAssetPath(sceneAsset)
            : string.Empty;

        if (string.Equals(
            scenePath,
            updatedPath,
            StringComparison.Ordinal))
        {
            return false;
        }

        scenePath = updatedPath;
        return true;
    }

    /// <summary>
    /// Assigns a generated or existing branch scene from an Editor tool.
    /// </summary>
    public void SetScene(SceneAsset newSceneAsset)
    {
        sceneAsset = newSceneAsset;
        SynchronizeScenePath();
    }

#endif
}
