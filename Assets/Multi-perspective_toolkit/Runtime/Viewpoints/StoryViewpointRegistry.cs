using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Discovers and indexes all StoryViewpoint components in one branch scene.
///
/// The registry provides runtime lookup by viewpoint ID and reports invalid or
/// duplicated IDs. Place one registry in every generated branch scene.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryViewpointRegistry : MonoBehaviour
{
    [Header("Discovery")]

    [SerializeField]
    [Tooltip(
        "Optional root containing all viewpoints. When empty, the complete " +
        "scene is searched."
    )]
    private Transform viewpointsRoot;

    [SerializeField]
    [Tooltip(
        "Include inactive viewpoint GameObjects when building the registry."
    )]
    private bool includeInactive = true;

    [SerializeField]
    [Tooltip(
        "Automatically rebuild the registry when this component starts."
    )]
    private bool rebuildOnAwake = true;

    private readonly Dictionary<string, StoryViewpoint> viewpointsById =
        new Dictionary<string, StoryViewpoint>(
            StringComparer.Ordinal
        );

    private readonly List<StoryViewpoint> discoveredViewpoints =
        new List<StoryViewpoint>();

    /// <summary>
    /// Number of valid, uniquely indexed viewpoints.
    /// </summary>
    public int RegisteredCount => viewpointsById.Count;

    /// <summary>
    /// All StoryViewpoint components discovered during the latest rebuild.
    /// This list may include viewpoints with missing or duplicated IDs.
    /// </summary>
    public IReadOnlyList<StoryViewpoint> DiscoveredViewpoints =>
        discoveredViewpoints;

    private void Awake()
    {
        if (rebuildOnAwake)
        {
            Rebuild();
        }
    }

    /// <summary>
    /// Searches the configured hierarchy or scene and rebuilds the lookup map.
    ///
    /// Returns true when every discovered viewpoint has a valid, unique ID.
    /// </summary>
    public bool Rebuild()
    {
        viewpointsById.Clear();
        discoveredViewpoints.Clear();

        StoryViewpoint[] viewpoints = DiscoverViewpoints();

        bool valid = true;

        foreach (StoryViewpoint viewpoint in viewpoints)
        {
            if (viewpoint == null)
            {
                continue;
            }

            discoveredViewpoints.Add(viewpoint);

            if (!viewpoint.HasValidId)
            {
                Debug.LogError(
                    $"StoryViewpoint '{viewpoint.name}' in scene " +
                    $"'{gameObject.scene.name}' has an empty viewpoint ID.",
                    viewpoint
                );

                valid = false;
                continue;
            }

            if (viewpointsById.TryGetValue(
                    viewpoint.ViewpointId,
                    out StoryViewpoint existing))
            {
                Debug.LogError(
                    $"Duplicate viewpoint ID '{viewpoint.ViewpointId}' " +
                    $"found in scene '{gameObject.scene.name}'. " +
                    $"Objects: '{existing.name}' and '{viewpoint.name}'.",
                    viewpoint
                );

                valid = false;
                continue;
            }

            viewpointsById.Add(
                viewpoint.ViewpointId,
                viewpoint
            );
        }

        return valid;
    }

    /// <summary>
    /// Finds a registered viewpoint by stable identifier.
    /// </summary>
    public bool TryGetViewpoint(
        string viewpointId,
        out StoryViewpoint result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(viewpointId))
        {
            return false;
        }

        if (viewpointsById.Count == 0)
        {
            Rebuild();
        }

        return viewpointsById.TryGetValue(
            viewpointId,
            out result
        );
    }

    /// <summary>
    /// Returns a registered viewpoint by ID, or null when it cannot be found.
    /// </summary>
    public StoryViewpoint GetViewpoint(string viewpointId)
    {
        return TryGetViewpoint(
            viewpointId,
            out StoryViewpoint result
        )
            ? result
            : null;
    }

    /// <summary>
    /// Indicates whether a valid registered viewpoint exists for the ID.
    /// </summary>
    public bool Contains(string viewpointId)
    {
        return TryGetViewpoint(
            viewpointId,
            out _
        );
    }

    /// <summary>
    /// Finds a StoryViewpointRegistry in the specified loaded scene.
    /// </summary>
    public static bool TryFindInScene(
        Scene scene,
        out StoryViewpointRegistry result)
    {
        result = null;

        if (!scene.IsValid() || !scene.isLoaded)
        {
            return false;
        }

        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            StoryViewpointRegistry registry =
                rootObject.GetComponentInChildren<StoryViewpointRegistry>(
                    true
                );

            if (registry == null)
            {
                continue;
            }

            result = registry;
            return true;
        }

        return false;
    }

    private StoryViewpoint[] DiscoverViewpoints()
    {
        if (viewpointsRoot != null)
        {
            return viewpointsRoot.GetComponentsInChildren<StoryViewpoint>(
                includeInactive
            );
        }

        List<StoryViewpoint> results =
            new List<StoryViewpoint>();

        Scene scene = gameObject.scene;

        if (!scene.IsValid() || !scene.isLoaded)
        {
            return Array.Empty<StoryViewpoint>();
        }

        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            StoryViewpoint[] rootViewpoints =
                rootObject.GetComponentsInChildren<StoryViewpoint>(
                    includeInactive
                );

            results.AddRange(rootViewpoints);
        }

        return results.ToArray();
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            Rebuild();
        }
    }

#endif
}
