using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Coordinates navigation between story branches and viewpoints.
///
/// A branch maps to one Unity scene. When the requested branch is not loaded,
/// the manager loads its scene first. It then finds the scene's
/// StoryViewpointRegistry and moves the configured rig to the requested
/// StoryViewpoint.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryNavigationManager : MonoBehaviour
{
    [Header("Story")]

    [SerializeField]
    [Tooltip("Story definition used to resolve branches and viewpoints.")]
    private StoryDefinition storyDefinition;

    [Header("Movement")]

    [SerializeField]
    [Tooltip("Component responsible for positioning the camera or XR Origin.")]
    private StoryRigMover rigMover;

    [Header("Scene Loading")]

    [SerializeField]
    [Tooltip(
        "When enabled, branch scenes are loaded with LoadSceneMode.Single. " +
        "Disable this only when using a persistent bootstrap scene."
    )]
    private bool replaceCurrentScene = true;

    [SerializeField]
    [Tooltip(
        "When enabled, the manager object survives scene changes. " +
        "This is useful when branch scenes are loaded in Single mode."
    )]
    private bool persistAcrossScenes = true;

    [Header("Events")]

    [SerializeField]
    private UnityEvent navigationStarted;

    [SerializeField]
    private UnityEvent navigationCompleted;

    [SerializeField]
    private UnityEvent navigationFailed;

    private Coroutine navigationCoroutine;
    private string currentBranchId;

    public StoryDefinition StoryDefinition => storyDefinition;
    public string CurrentBranchId => currentBranchId;
    public bool IsNavigating => navigationCoroutine != null;

    private void Awake()
    {
        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>
    /// Starts navigation to a branch and viewpoint.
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
    /// Starts navigation using a structured request.
    /// </summary>
    public void NavigateTo(StoryNavigationRequest request)
    {
        if (navigationCoroutine != null)
        {
            StopCoroutine(navigationCoroutine);
            navigationCoroutine = null;
        }

        navigationCoroutine =
            StartCoroutine(
                NavigateRoutine(request)
            );
    }

    private IEnumerator NavigateRoutine(
        StoryNavigationRequest request)
    {
        navigationStarted?.Invoke();

        if (!ValidateRequest(
                request,
                out StoryBranch branch))
        {
            FailNavigation();
            yield break;
        }

        Scene branchScene =
            FindLoadedScene(branch.ScenePath);

        if (!branchScene.IsValid() || !branchScene.isLoaded)
        {
            LoadSceneMode loadMode = replaceCurrentScene
                ? LoadSceneMode.Single
                : LoadSceneMode.Additive;

            AsyncOperation loadOperation =
                SceneManager.LoadSceneAsync(
                    branch.ScenePath,
                    loadMode
                );

            if (loadOperation == null)
            {
                Debug.LogError(
                    $"Unity could not start loading branch scene " +
                    $"'{branch.ScenePath}'.",
                    this
                );

                FailNavigation();
                yield break;
            }

            while (!loadOperation.isDone)
            {
                yield return null;
            }

            branchScene =
                FindLoadedScene(branch.ScenePath);
        }

        if (!branchScene.IsValid() || !branchScene.isLoaded)
        {
            Debug.LogError(
                $"Branch scene '{branch.ScenePath}' is not loaded.",
                this
            );

            FailNavigation();
            yield break;
        }

        SceneManager.SetActiveScene(branchScene);

        if (!StoryViewpointRegistry.TryFindInScene(
                branchScene,
                out StoryViewpointRegistry registry))
        {
            Debug.LogError(
                $"No StoryViewpointRegistry was found in scene " +
                $"'{branchScene.name}'.",
                this
            );

            FailNavigation();
            yield break;
        }

        if (!registry.Rebuild())
        {
            Debug.LogError(
                $"The viewpoint registry in scene '{branchScene.name}' " +
                "contains invalid or duplicated IDs.",
                registry
            );

            FailNavigation();
            yield break;
        }

        if (!registry.TryGetViewpoint(
                request.ViewpointId,
                out StoryViewpoint viewpoint))
        {
            Debug.LogError(
                $"Viewpoint '{request.ViewpointId}' was not found in " +
                $"branch scene '{branchScene.name}'.",
                registry
            );

            FailNavigation();
            yield break;
        }

        if (rigMover == null)
        {
            rigMover = FindFirstObjectByType<StoryRigMover>();
        }

        if (rigMover == null ||
            !rigMover.MoveTo(viewpoint.NavigationTarget))
        {
            Debug.LogError(
                "Navigation could not move the story rig.",
                this
            );

            FailNavigation();
            yield break;
        }

        currentBranchId = branch.BranchId;
        navigationCoroutine = null;
        navigationCompleted?.Invoke();
    }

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
                $"Branch '{request.BranchId}' does not exist in story " +
                $"'{storyDefinition.StoryTitle}'.",
                this
            );

            return false;
        }

        if (!branch.TryGetViewpoint(
                request.ViewpointId,
                out _))
        {
            Debug.LogError(
                $"Viewpoint '{request.ViewpointId}' is not defined in " +
                $"branch '{branch.BranchTitle}'.",
                this
            );

            return false;
        }

        if (!branch.HasSceneReference)
        {
            Debug.LogError(
                $"Branch '{branch.BranchTitle}' has no Unity scene assigned.",
                this
            );

            return false;
        }

        return true;
    }

    private static Scene FindLoadedScene(string scenePath)
    {
        string sceneName =
            System.IO.Path.GetFileNameWithoutExtension(
                scenePath
            );

        return SceneManager.GetSceneByName(sceneName);
    }

    private void FailNavigation()
    {
        navigationCoroutine = null;
        navigationFailed?.Invoke();
    }
}
