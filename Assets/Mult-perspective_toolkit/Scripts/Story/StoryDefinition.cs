using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Defines a complete multiperspective immersive data story.
///
/// The story contains multiple branches. Each branch represents a perspective,
/// stakeholder, interpretation, topic, or narrative path. Each scene inside a
/// branch is represented by one button in the radial menu.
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

    [Header("Story Structure")]

    [SerializeField]
    [Tooltip(
        "Perspectives, stakeholders, interpretations, or narrative paths " +
        "included in this story."
    )]
    private List<StoryBranch> branches = new List<StoryBranch>();

    /// <summary>
    /// Stable identifier of the complete story.
    /// </summary>
    public string StoryId => storyId;

    /// <summary>
    /// Human-readable title of the complete story.
    /// </summary>
    public string StoryTitle => storyTitle;

    /// <summary>
    /// General description of the complete story.
    /// </summary>
    public string Description => description;

    /// <summary>
    /// Read-only access to the story branches.
    /// </summary>
    public IReadOnlyList<StoryBranch> Branches => branches;

    /// <summary>
    /// Number of branches included in the story.
    /// </summary>
    public int BranchCount => branches != null
        ? branches.Count
        : 0;

    /// <summary>
    /// Returns the total number of narrative scenes across all branches.
    /// </summary>
    public int GetTotalSceneCount()
    {
        if (branches == null)
        {
            return 0;
        }

        int totalSceneCount = 0;

        foreach (StoryBranch branch in branches)
        {
            if (branch != null)
            {
                totalSceneCount += branch.SceneCount;
            }
        }

        return totalSceneCount;
    }

    /// <summary>
    /// Returns a branch by index.
    ///
    /// Returns null when the index is outside the valid range.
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
    /// Searches for a narrative scene using its stable identifier.
    /// </summary>
    public bool TryGetScene(
        string requestedSceneId,
        out StoryScene result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(requestedSceneId) ||
            branches == null)
        {
            return false;
        }

        foreach (StoryBranch branch in branches)
        {
            if (branch == null ||
                branch.Scenes == null)
            {
                continue;
            }

            foreach (StoryScene storyScene in branch.Scenes)
            {
                if (storyScene == null)
                {
                    continue;
                }

                if (string.Equals(
                    storyScene.SceneId,
                    requestedSceneId,
                    StringComparison.Ordinal))
                {
                    result = storyScene;
                    return true;
                }
            }
        }

        return false;
    }

#if UNITY_EDITOR

    /// <summary>
    /// Called by Unity when this asset is loaded or modified in the Inspector.
    ///
    /// The actual AssetDatabase operation is delayed until the next editor
    /// update because OnValidate can be invoked outside the main editor thread.
    /// </summary>
    private void OnValidate()
    {
        EditorApplication.delayCall -= SynchronizeScenePathsDelayed;
        EditorApplication.delayCall += SynchronizeScenePathsDelayed;
    }

    /// <summary>
    /// Synchronizes all editor SceneAsset references with their runtime paths.
    /// </summary>
    private void SynchronizeScenePathsDelayed()
    {
        if (this == null)
        {
            return;
        }

        bool changed = SynchronizeScenePaths();

        if (changed)
        {
            EditorUtility.SetDirty(this);
        }
    }

    /// <summary>
    /// Updates the serialized runtime scene path for every narrative scene.
    ///
    /// This method can also be called explicitly from a custom editor.
    /// </summary>
    public bool SynchronizeScenePaths()
    {
        if (branches == null)
        {
            return false;
        }

        bool changed = false;

        foreach (StoryBranch branch in branches)
        {
            if (branch == null ||
                branch.Scenes == null)
            {
                continue;
            }

            foreach (StoryScene storyScene in branch.Scenes)
            {
                if (storyScene == null)
                {
                    continue;
                }

                changed |= storyScene.SynchronizeScenePath();
            }
        }

        return changed;
    }

#endif
}

/// <summary>
/// Represents one perspective, stakeholder, interpretation, topic,
/// or narrative path within the immersive story.
/// </summary>
[Serializable]
public sealed class StoryBranch
{
    [SerializeField]
    [Tooltip("Stable identifier used internally for this branch.")]
    private string branchId;

    [SerializeField]
    [Tooltip("Human-readable name of the represented perspective.")]
    private string branchTitle;

    [SerializeField]
    [TextArea(2, 5)]
    [Tooltip("Description of the perspective represented by this branch.")]
    private string description;

    [SerializeField]
    [Tooltip(
        "Ordered narrative scenes belonging to this perspective. " +
        "Their order determines their depth in the radial menu."
    )]
    private List<StoryScene> scenes = new List<StoryScene>();

    /// <summary>
    /// Stable identifier of this branch.
    /// </summary>
    public string BranchId => branchId;

    /// <summary>
    /// Human-readable title of this branch.
    /// </summary>
    public string BranchTitle => branchTitle;

    /// <summary>
    /// Description of the perspective represented by this branch.
    /// </summary>
    public string Description => description;

    /// <summary>
    /// Read-only access to the ordered narrative scenes.
    /// </summary>
    public IReadOnlyList<StoryScene> Scenes => scenes;

    /// <summary>
    /// Number of narrative scenes in this branch.
    /// </summary>
    public int SceneCount => scenes != null
        ? scenes.Count
        : 0;

    /// <summary>
    /// Returns a narrative scene by index.
    ///
    /// Returns null when the index is outside the valid range.
    /// </summary>
    public StoryScene GetScene(int sceneIndex)
    {
        if (scenes == null ||
            sceneIndex < 0 ||
            sceneIndex >= scenes.Count)
        {
            return null;
        }

        return scenes[sceneIndex];
    }
}

/// <summary>
/// Represents one narrative scene in a story branch.
///
/// Each StoryScene is represented by one generated radial-menu button.
/// Selecting that button should load the associated Unity scene.
/// </summary>
[Serializable]
public sealed class StoryScene
{
    [SerializeField]
    [Tooltip("Stable identifier used internally for this narrative scene.")]
    private string sceneId;

    [SerializeField]
    [Tooltip("Title displayed on the radial-menu button.")]
    private string displayTitle;

    [SerializeField]
    [TextArea(2, 6)]
    [Tooltip("Description or summary of the narrative scene.")]
    private string description;

#if UNITY_EDITOR

    [SerializeField]
    [Tooltip(
        "Unity scene opened when the corresponding radial-menu button " +
        "is selected."
    )]
    private SceneAsset sceneAsset;

#endif

    /*
     * SceneAsset belongs to UnityEditor and is unavailable in runtime builds.
     *
     * For that reason, the selected asset path is copied into this serialized
     * string. Runtime scene-loading components use this path instead of the
     * editor-only SceneAsset reference.
     */
    [SerializeField]
    [HideInInspector]
    private string scenePath;

    /// <summary>
    /// Stable identifier of the narrative scene.
    /// </summary>
    public string SceneId => sceneId;

    /// <summary>
    /// Title displayed on the radial-menu button.
    /// </summary>
    public string DisplayTitle => displayTitle;

    /// <summary>
    /// Description or summary of the narrative scene.
    /// </summary>
    public string Description => description;

    /// <summary>
    /// Runtime-safe path of the associated Unity scene.
    ///
    /// Example:
    /// Assets/Scenes/Story/CitizenPerspective.unity
    /// </summary>
    public string ScenePath => scenePath;

    /// <summary>
    /// Indicates whether this narrative scene has a valid serialized path.
    ///
    /// This does not verify that the scene is included in the Build Profile.
    /// </summary>
    public bool HasSceneReference =>
        !string.IsNullOrWhiteSpace(scenePath);

#if UNITY_EDITOR

    /// <summary>
    /// Editor-only access to the selected Unity SceneAsset.
    /// </summary>
    public SceneAsset SceneAsset => sceneAsset;

    /// <summary>
    /// Copies the selected SceneAsset path into the runtime-safe scenePath.
    ///
    /// Returns true when the stored path was modified.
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

#endif
}