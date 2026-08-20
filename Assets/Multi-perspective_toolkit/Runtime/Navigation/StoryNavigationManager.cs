using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Coordinates navigation between the shared story origin,
/// story branches and spatial viewpoints.
///
/// The Shared Origin is the initial narrative state of the experience.
///
/// Narrative scenes are loaded additively. Only one narrative state
/// should remain active at a time:
///
/// SharedOrigin
///
/// or:
///
/// ActiveBranch
///
/// Viewpoint transitions inside the same branch do not reload the scene.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryNavigationManager : MonoBehaviour
{
    [Header("Story")]

    [SerializeField]
    [Tooltip(
        "Story definition used to resolve the shared origin, " +
        "branches and viewpoints."
    )]
    private StoryDefinition storyDefinition;

    [Header("Movement")]

    [SerializeField]
    [Tooltip(
        "Component responsible for positioning the camera or XR Origin."
    )]
    private StoryRigMover rigMover;

    [Header("Events")]

    [SerializeField]
    private UnityEvent navigationStarted;

    [SerializeField]
    private UnityEvent navigationCompleted;

    [SerializeField]
    private UnityEvent navigationFailed;

    private Coroutine navigationCoroutine;

    /*
     * Runtime-only viewpoint progress.
     * This dictionary is never serialized or written to disk.
     */
    private readonly Dictionary<string, StoryViewpointProgress> viewpointProgress =
        new Dictionary<string, StoryViewpointProgress>();

    /// <summary>
    /// Raised whenever the runtime progress of a viewpoint changes.
    /// Arguments: branchId, viewpointId, new progress state.
    /// </summary>
    public event Action<string, string, StoryViewpointProgress> ViewpointProgressChanged;

    /*
     * Current narrative state.
     */
    private string currentBranchId;
    private string currentBranchScenePath;
    private string currentViewpointId;

    private bool isAtOrigin;

    /*
     * Active media/state components.
     */
    private StoryViewpoint activeViewpoint;
    private StoryOriginMediaController activeOriginMedia;

    public StoryDefinition StoryDefinition =>
        storyDefinition;

    public string CurrentBranchId =>
        currentBranchId;

    public string CurrentBranchScenePath =>
        currentBranchScenePath;

    public string CurrentViewpointId =>
        currentViewpointId;

    public StoryViewpoint ActiveViewpoint =>
        activeViewpoint;

    public StoryOriginMediaController ActiveOriginMedia =>
        activeOriginMedia;

    public bool IsAtOrigin =>
        isAtOrigin;

    public bool IsNavigating =>
        navigationCoroutine != null;

    /// <summary>
    /// Returns the current runtime progress for one viewpoint.
    /// Viewpoint IDs are scoped by branch ID.
    /// </summary>
    public StoryViewpointProgress GetViewpointProgress(
        string branchId,
        string viewpointId)
    {
        if (string.IsNullOrWhiteSpace(branchId) ||
            string.IsNullOrWhiteSpace(viewpointId))
        {
            return StoryViewpointProgress.NotVisited;
        }

        string key = GetViewpointProgressKey(
            branchId,
            viewpointId
        );

        return viewpointProgress.TryGetValue(
            key,
            out StoryViewpointProgress progress
        )
            ? progress
            : StoryViewpointProgress.NotVisited;
    }

    /// <summary>
    /// Marks the currently active viewpoint as completed.
    /// Intended to be called by the active viewpoint media controller.
    /// </summary>
    public void MarkCurrentViewpointCompleted()
    {
        if (isAtOrigin ||
            string.IsNullOrWhiteSpace(currentBranchId) ||
            string.IsNullOrWhiteSpace(currentViewpointId))
        {
            return;
        }

        SetViewpointProgress(
            currentBranchId,
            currentViewpointId,
            StoryViewpointProgress.Completed
        );
    }

    /// <summary>
    /// Clears all runtime viewpoint progress for a restarted experience.
    /// No data is persisted between application sessions.
    /// </summary>
    public void ResetViewpointProgress()
    {
        viewpointProgress.Clear();
    }

    private void Start()
    {
        InitializeStartingState();
    }

    private void OnDisable()
    {
        if (activeViewpoint != null)
        {
            activeViewpoint.Exit();
            activeViewpoint = null;
        }

        if (activeOriginMedia != null)
        {
            activeOriginMedia.ExitOrigin();
            activeOriginMedia = null;
        }

        currentViewpointId = null;
    }

    // ---------------------------------------------------------------------
    // INITIAL STATE
    // ---------------------------------------------------------------------

    /// <summary>
    /// Initializes the navigation state when the experience starts
    /// with the Shared Origin scene already loaded.
    /// </summary>
    private void InitializeStartingState()
    {
        if (storyDefinition == null)
        {
            Debug.LogError(
                "StoryNavigationManager has no StoryDefinition assigned.",
                this
            );

            return;
        }

        StoryOriginDefinition origin =
            storyDefinition.SharedOrigin;

        if (origin == null)
        {
            Debug.LogError(
                "The StoryDefinition has no SharedOrigin definition.",
                this
            );

            return;
        }

        if (!origin.HasSceneReference)
        {
            Debug.LogError(
                "The Shared Origin has no Unity scene assigned.",
                this
            );

            return;
        }

        /*
         * The navigation manager may already belong to the
         * DontDestroyOnLoad scene. Therefore, do not use
         * gameObject.scene to determine the narrative state.
         */
        Scene originScene =
            FindLoadedScene(
                origin.ScenePath
            );

        /*
         * This can legitimately happen when a branch scene
         * is started directly while developing in the Editor.
         */
        if (!originScene.IsValid() ||
            !originScene.isLoaded)
        {
            return;
        }

        StoryOriginAnchor originAnchor =
            FindOriginAnchorInScene(
                originScene
            );

        if (originAnchor == null)
        {
            Debug.LogError(
                $"No {nameof(StoryOriginAnchor)} was found in " +
                $"starting scene '{originScene.name}'.",
                this
            );

            return;
        }

        ResolveRigMover();

        if (rigMover == null)
        {
            Debug.LogError(
                $"Navigation could not find a {nameof(StoryRigMover)}.",
                this
            );

            return;
        }

        if (!rigMover.MoveTo(
                originAnchor.NavigationTarget))
        {
            Debug.LogError(
                "Navigation could not move the story rig " +
                "to the Shared Origin during initialization.",
                this
            );

            return;
        }

        activeOriginMedia =
            FindOriginMediaInScene(
                originScene
            );

        currentBranchId = null;
        currentBranchScenePath = null;
        currentViewpointId = null;

        activeViewpoint = null;

        isAtOrigin = true;

        SceneManager.SetActiveScene(
            originScene
        );

        if (activeOriginMedia != null)
        {
            activeOriginMedia.EnterOrigin();
        }
    }

    // ---------------------------------------------------------------------
    // VIEWPOINT NAVIGATION
    // ---------------------------------------------------------------------

    /// <summary>
    /// Navigates to a viewpoint belonging to a specific branch.
    /// </summary>
    public void NavigateTo(
        string branchId,
        string viewpointId)
    {
        NavigateTo(
            new StoryNavigationRequest(
                branchId,
                viewpointId
            )
        );
    }

    /// <summary>
    /// Navigates using an explicit navigation request.
    /// </summary>
    public void NavigateTo(
        StoryNavigationRequest request)
    {
        if (navigationCoroutine != null)
        {
            Debug.LogWarning(
                "A story navigation operation is already running.",
                this
            );

            return;
        }

        navigationCoroutine =
            StartCoroutine(
                NavigateRoutine(request)
            );
    }

    // ---------------------------------------------------------------------
    // SHARED ORIGIN NAVIGATION
    // ---------------------------------------------------------------------

    /// <summary>
    /// Navigates to the common least-focalised origin of the story.
    /// </summary>
    public void NavigateToOrigin()
    {
        if (navigationCoroutine != null)
        {
            Debug.LogWarning(
                "A story navigation operation is already running.",
                this
            );

            return;
        }

        if (isAtOrigin)
        {
            return;
        }

        navigationCoroutine =
            StartCoroutine(
                NavigateToOriginRoutine()
            );
    }

    /// <summary>
    /// Loads and enters the shared story origin.
    /// </summary>
    private IEnumerator NavigateToOriginRoutine()
    {
        navigationStarted?.Invoke();

        if (storyDefinition == null)
        {
            Debug.LogError(
                "StoryNavigationManager has no StoryDefinition assigned.",
                this
            );

            FailNavigation();
            yield break;
        }

        StoryOriginDefinition origin =
            storyDefinition.SharedOrigin;

        if (origin == null)
        {
            Debug.LogError(
                "The StoryDefinition has no SharedOrigin definition.",
                this
            );

            FailNavigation();
            yield break;
        }

        if (!origin.HasSceneReference)
        {
            Debug.LogError(
                "The Shared Origin has no Unity scene assigned.",
                this
            );

            FailNavigation();
            yield break;
        }

        Scene destinationScene =
            FindLoadedScene(
                origin.ScenePath
            );

        bool destinationWasAlreadyLoaded =
            destinationScene.IsValid() &&
            destinationScene.isLoaded;

        if (!destinationWasAlreadyLoaded)
        {
            AsyncOperation loadOperation =
                SceneManager.LoadSceneAsync(
                    origin.ScenePath,
                    LoadSceneMode.Additive
                );

            if (loadOperation == null)
            {
                Debug.LogError(
                    "Unity could not start loading shared-origin scene " +
                    $"'{origin.ScenePath}'.",
                    this
                );

                FailNavigation();
                yield break;
            }

            while (!loadOperation.isDone)
            {
                yield return null;
            }

            destinationScene =
                FindLoadedScene(
                    origin.ScenePath
                );
        }

        if (!destinationScene.IsValid() ||
            !destinationScene.isLoaded)
        {
            Debug.LogError(
                $"Shared-origin scene '{origin.ScenePath}' " +
                "is not loaded.",
                this
            );

            FailNavigation();
            yield break;
        }

        StoryOriginAnchor originAnchor =
            FindOriginAnchorInScene(
                destinationScene
            );

        if (originAnchor == null)
        {
            Debug.LogError(
                $"No {nameof(StoryOriginAnchor)} was found in " +
                $"shared-origin scene '{destinationScene.name}'.",
                this
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        StoryOriginMediaController originMedia =
            FindOriginMediaInScene(
                destinationScene
            );

        ResolveRigMover();

        if (rigMover == null)
        {
            Debug.LogError(
                $"Navigation could not find a {nameof(StoryRigMover)}.",
                this
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        StoryViewpoint previousViewpoint =
            activeViewpoint;

        if (previousViewpoint != null)
        {
            previousViewpoint.Exit();
        }

        if (!rigMover.MoveTo(
                originAnchor.NavigationTarget))
        {
            Debug.LogError(
                "Navigation could not move the story rig " +
                "to the Shared Origin.",
                this
            );

            if (previousViewpoint != null)
            {
                previousViewpoint.Enter();
            }

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        string previousBranchScenePath =
            currentBranchScenePath;

        currentBranchId = null;
        currentBranchScenePath = null;
        currentViewpointId = null;

        activeViewpoint = null;

        activeOriginMedia =
            originMedia;

        isAtOrigin =
            true;

        SceneManager.SetActiveScene(
            destinationScene
        );

        if (activeOriginMedia != null)
        {
            activeOriginMedia.EnterOrigin();
        }

        if (!string.IsNullOrWhiteSpace(
                previousBranchScenePath))
        {
            Scene previousBranchScene =
                FindLoadedScene(
                    previousBranchScenePath
                );

            if (previousBranchScene.IsValid() &&
                previousBranchScene.isLoaded)
            {
                yield return UnloadSceneSafely(
                    previousBranchScene
                );
            }
        }

        CompleteNavigation();
    }

    // ---------------------------------------------------------------------
    // BRANCH / VIEWPOINT NAVIGATION
    // ---------------------------------------------------------------------

    private IEnumerator NavigateRoutine(
        StoryNavigationRequest request)
    {
        navigationStarted?.Invoke();

        if (!ValidateRequest(
                request,
                out StoryBranch destinationBranch))
        {
            FailNavigation();
            yield break;
        }

        Scene destinationScene =
            FindLoadedScene(
                destinationBranch.ScenePath
            );

        bool destinationWasAlreadyLoaded =
            destinationScene.IsValid() &&
            destinationScene.isLoaded;

        if (!destinationWasAlreadyLoaded)
        {
            AsyncOperation loadOperation =
                SceneManager.LoadSceneAsync(
                    destinationBranch.ScenePath,
                    LoadSceneMode.Additive
                );

            if (loadOperation == null)
            {
                Debug.LogError(
                    "Unity could not start loading branch scene " +
                    $"'{destinationBranch.ScenePath}'.",
                    this
                );

                FailNavigation();
                yield break;
            }

            while (!loadOperation.isDone)
            {
                yield return null;
            }

            destinationScene =
                FindLoadedScene(
                    destinationBranch.ScenePath
                );
        }

        if (!destinationScene.IsValid() ||
            !destinationScene.isLoaded)
        {
            Debug.LogError(
                $"Branch scene '{destinationBranch.ScenePath}' " +
                "is not loaded.",
                this
            );

            FailNavigation();
            yield break;
        }

        if (!StoryViewpointRegistry.TryFindInScene(
                destinationScene,
                out StoryViewpointRegistry registry))
        {
            Debug.LogError(
                $"No {nameof(StoryViewpointRegistry)} was found " +
                $"in scene '{destinationScene.name}'.",
                this
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        if (!registry.Rebuild())
        {
            Debug.LogError(
                $"The viewpoint registry in scene " +
                $"'{destinationScene.name}' contains invalid " +
                "or duplicated IDs.",
                registry
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        if (!registry.TryGetViewpoint(
                request.ViewpointId,
                out StoryViewpoint viewpoint))
        {
            Debug.LogError(
                $"Viewpoint '{request.ViewpointId}' was not found " +
                $"in branch scene '{destinationScene.name}'.",
                registry
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        ResolveRigMover();

        if (rigMover == null)
        {
            Debug.LogError(
                $"Navigation could not find a {nameof(StoryRigMover)}.",
                this
            );

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        StoryViewpoint previousViewpoint =
            activeViewpoint;

        StoryOriginMediaController previousOriginMedia =
            activeOriginMedia;

        string previousBranchScenePath =
            currentBranchScenePath;

        bool wasAtOrigin =
            isAtOrigin;

        if (previousViewpoint != null &&
            previousViewpoint != viewpoint)
        {
            previousViewpoint.Exit();
        }

        if (previousOriginMedia != null)
        {
            previousOriginMedia.ExitOrigin();
        }

        if (!rigMover.MoveTo(
                viewpoint.NavigationTarget))
        {
            Debug.LogError(
                "Navigation could not move the story rig.",
                this
            );

            if (previousViewpoint != null &&
                previousViewpoint != viewpoint)
            {
                previousViewpoint.Enter();
            }

            if (previousOriginMedia != null)
            {
                previousOriginMedia.EnterOrigin();
            }

            if (!destinationWasAlreadyLoaded)
            {
                yield return UnloadSceneSafely(
                    destinationScene
                );
            }

            FailNavigation();
            yield break;
        }

        currentBranchId =
            destinationBranch.BranchId;

        currentBranchScenePath =
            destinationBranch.ScenePath;

        currentViewpointId =
            viewpoint.ViewpointId;

        activeViewpoint =
            viewpoint;

        activeOriginMedia =
            null;

        isAtOrigin =
            false;

        SceneManager.SetActiveScene(
            destinationScene
        );

        activeViewpoint.Enter();

        /*
         * A viewpoint becomes partially viewed only after navigation has
         * succeeded and the destination viewpoint has actually been entered.
         * Completed viewpoints never regress back to Partial.
         */
        SetViewpointProgress(
            currentBranchId,
            currentViewpointId,
            StoryViewpointProgress.Partial
        );

        /*
         * If we arrived from another branch, unload the previous branch.
         */
        if (!string.IsNullOrWhiteSpace(
                previousBranchScenePath) &&
            !PathsMatch(
                previousBranchScenePath,
                currentBranchScenePath))
        {
            Scene previousScene =
                FindLoadedScene(
                    previousBranchScenePath
                );

            if (previousScene.IsValid() &&
                previousScene.isLoaded)
            {
                yield return UnloadSceneSafely(
                    previousScene
                );
            }
        }

        /*
         * If we arrived from the Shared Origin,
         * unload the origin narrative scene.
         *
         * Persistent systems survive because they belong to
         * PersistentStorySystem and have already been moved to
         * DontDestroyOnLoad.
         */
        if (wasAtOrigin &&
            storyDefinition.SharedOrigin != null &&
            storyDefinition.SharedOrigin.HasSceneReference)
        {
            string originScenePath =
                storyDefinition.SharedOrigin.ScenePath;

            if (!PathsMatch(
                    originScenePath,
                    currentBranchScenePath))
            {
                Scene originScene =
                    FindLoadedScene(
                        originScenePath
                    );

                if (originScene.IsValid() &&
                    originScene.isLoaded)
                {
                    yield return UnloadSceneSafely(
                        originScene
                    );
                }
            }
        }

        CompleteNavigation();
    }

    // ---------------------------------------------------------------------
    // REQUEST VALIDATION
    // ---------------------------------------------------------------------

    private bool ValidateRequest(
        StoryNavigationRequest request,
        out StoryBranch branch)
    {
        branch = null;

        if (storyDefinition == null)
        {
            Debug.LogError(
                "StoryNavigationManager has no StoryDefinition assigned.",
                this
            );

            return false;
        }

        if (!request.IsValid)
        {
            Debug.LogError(
                $"Invalid navigation request: '{request}'.",
                this
            );

            return false;
        }

        if (!storyDefinition.TryGetBranch(
                request.BranchId,
                out branch))
        {
            Debug.LogError(
                $"Branch '{request.BranchId}' does not exist " +
                $"in story '{storyDefinition.StoryTitle}'.",
                this
            );

            return false;
        }

        if (!branch.TryGetViewpoint(
                request.ViewpointId,
                out _))
        {
            Debug.LogError(
                $"Viewpoint '{request.ViewpointId}' is not defined " +
                $"in branch '{branch.BranchTitle}'.",
                this
            );

            return false;
        }

        if (!branch.HasSceneReference)
        {
            Debug.LogError(
                $"Branch '{branch.BranchTitle}' has no Unity " +
                "scene assigned.",
                this
            );

            return false;
        }

        return true;
    }

    // ---------------------------------------------------------------------
    // ORIGIN DISCOVERY
    // ---------------------------------------------------------------------

    /// <summary>
    /// Finds the origin anchor belonging specifically to a scene.
    /// </summary>
    private static StoryOriginAnchor FindOriginAnchorInScene(
        Scene scene)
    {
        if (!scene.IsValid() ||
            !scene.isLoaded)
        {
            return null;
        }

        GameObject[] rootObjects =
            scene.GetRootGameObjects();

        foreach (GameObject rootObject in rootObjects)
        {
            if (rootObject == null)
            {
                continue;
            }

            StoryOriginAnchor anchor =
                rootObject
                    .GetComponentInChildren<StoryOriginAnchor>(
                        true
                    );

            if (anchor != null)
            {
                return anchor;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the origin media controller belonging specifically
    /// to a scene.
    /// </summary>
    private static StoryOriginMediaController FindOriginMediaInScene(
        Scene scene)
    {
        if (!scene.IsValid() ||
            !scene.isLoaded)
        {
            return null;
        }

        GameObject[] rootObjects =
            scene.GetRootGameObjects();

        foreach (GameObject rootObject in rootObjects)
        {
            if (rootObject == null)
            {
                continue;
            }

            StoryOriginMediaController controller =
                rootObject
                    .GetComponentInChildren<StoryOriginMediaController>(
                        true
                    );

            if (controller != null)
            {
                return controller;
            }
        }

        return null;
    }

    // ---------------------------------------------------------------------
    // COMPONENT RESOLUTION
    // ---------------------------------------------------------------------

    private void ResolveRigMover()
    {
        if (rigMover != null)
        {
            return;
        }

        rigMover =
            FindFirstObjectByType<StoryRigMover>();
    }

    // ---------------------------------------------------------------------
    // SCENE MANAGEMENT
    // ---------------------------------------------------------------------

    private static IEnumerator UnloadSceneSafely(
        Scene scene)
    {
        if (!scene.IsValid() ||
            !scene.isLoaded)
        {
            yield break;
        }

        AsyncOperation unloadOperation =
            SceneManager.UnloadSceneAsync(
                scene
            );

        if (unloadOperation == null)
        {
            yield break;
        }

        while (!unloadOperation.isDone)
        {
            yield return null;
        }
    }

    private static Scene FindLoadedScene(
        string scenePath)
    {
        if (string.IsNullOrWhiteSpace(
                scenePath))
        {
            return default;
        }

        string normalizedRequestedPath =
            NormalizePath(
                scenePath
            );

        /*
         * Prefer exact path matching.
         */
        for (
            int sceneIndex = 0;
            sceneIndex < SceneManager.sceneCount;
            sceneIndex++)
        {
            Scene loadedScene =
                SceneManager.GetSceneAt(
                    sceneIndex
                );

            if (!loadedScene.IsValid())
            {
                continue;
            }

            if (PathsMatch(
                    loadedScene.path,
                    normalizedRequestedPath))
            {
                return loadedScene;
            }
        }

        /*
         * Fall back to scene name.
         */
        string sceneName =
            Path.GetFileNameWithoutExtension(
                normalizedRequestedPath
            );

        return SceneManager.GetSceneByName(
            sceneName
        );
    }

    private static bool PathsMatch(
        string firstPath,
        string secondPath)
    {
        return string.Equals(
            NormalizePath(firstPath),
            NormalizePath(secondPath),
            System.StringComparison.OrdinalIgnoreCase
        );
    }

    private static string NormalizePath(
        string path)
    {
        return string.IsNullOrWhiteSpace(path)
            ? string.Empty
            : path.Replace("\\", "/").Trim();
    }

    // ---------------------------------------------------------------------
    // VIEWPOINT PROGRESS
    // ---------------------------------------------------------------------

    private void SetViewpointProgress(
        string branchId,
        string viewpointId,
        StoryViewpointProgress newProgress)
    {
        if (string.IsNullOrWhiteSpace(branchId) ||
            string.IsNullOrWhiteSpace(viewpointId))
        {
            return;
        }

        StoryViewpointProgress currentProgress =
            GetViewpointProgress(
                branchId,
                viewpointId
            );

        /*
         * Progress is monotonic:
         * NotVisited -> Partial -> Completed.
         */
        if (newProgress <= currentProgress)
        {
            return;
        }

        string key = GetViewpointProgressKey(
            branchId,
            viewpointId
        );

        viewpointProgress[key] =
            newProgress;

        ViewpointProgressChanged?.Invoke(
            branchId,
            viewpointId,
            newProgress
        );
    }

    private static string GetViewpointProgressKey(
        string branchId,
        string viewpointId)
    {
        return branchId.Trim() + ":" + viewpointId.Trim();
    }

    // ---------------------------------------------------------------------
    // NAVIGATION COMPLETION
    // ---------------------------------------------------------------------

    private void CompleteNavigation()
    {
        navigationCoroutine = null;

        navigationCompleted?.Invoke();
    }

    private void FailNavigation()
    {
        navigationCoroutine = null;

        navigationFailed?.Invoke();
    }
}