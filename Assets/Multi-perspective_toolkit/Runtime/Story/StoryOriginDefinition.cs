using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Defines the shared, least-focalised origin of a multiperspective story.
///
/// The origin belongs to no individual branch or stakeholder. It represents
/// the common narrative position from which perspectival deepening begins.
/// </summary>
[Serializable]
public sealed class StoryOriginDefinition
{
    [Header("Origin Information")]

    [SerializeField]
    [Tooltip("Human-readable title of the shared story origin.")]
    private string title = "Shared Origin";

    [SerializeField]
    [TextArea(2, 6)]
    [Tooltip(
        "Description of the common, least-focalised narrative position."
    )]
    private string description;

    [SerializeField]
    [Tooltip(
        "Thumbnail image used to represent the shared origin in the radial menu."
    )]
    private Sprite thumbnail;

    [Header("Origin Scene")]

#if UNITY_EDITOR

    [SerializeField]
    [Tooltip(
        "Unity scene representing the shared origin of the story."
    )]
    private SceneAsset sceneAsset;

#endif

    [SerializeField]
    [HideInInspector]
    private string scenePath;

    /// <summary>
    /// Human-readable title of the shared origin.
    /// </summary>
    public string Title => title;

    /// <summary>
    /// Description of the shared origin.
    /// </summary>
    public string Description => description;

    /// <summary>
    /// Thumbnail used by UI elements representing the shared origin.
    /// </summary>
    public Sprite Thumbnail => thumbnail;

    /// <summary>
    /// Runtime-safe path of the shared-origin Unity scene.
    /// </summary>
    public string ScenePath => scenePath;

    /// <summary>
    /// Indicates whether a scene has been assigned to the origin.
    /// </summary>
    public bool HasSceneReference =>
        !string.IsNullOrWhiteSpace(scenePath);

#if UNITY_EDITOR

    /// <summary>
    /// Editor-only access to the assigned SceneAsset.
    /// </summary>
    public SceneAsset SceneAsset => sceneAsset;

    /// <summary>
    /// Synchronizes the editor SceneAsset with its runtime-safe scene path.
    ///
    /// Returns true when the stored path changes.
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
    /// Assigns a scene from an Editor generation tool.
    /// </summary>
    public void SetScene(SceneAsset newSceneAsset)
    {
        sceneAsset = newSceneAsset;
        SynchronizeScenePath();
    }

#endif
}