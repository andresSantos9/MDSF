using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Coordinates navigation between story branches and viewpoints.
///
/// The bootstrap scene remains loaded. Branch scenes are loaded additively.
/// When navigation changes to another branch, the previously active branch
/// scene is unloaded after the destination scene has been loaded and validated.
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

    [Header("Persistence")]

    [SerializeField]
    [Tooltip(
        "Keep this navigation system alive while branch scenes are loaded " +
        "and unloaded."
    )]
    
    private bool persistAcrossScenes = true;

    [Header("Introduction")]

    [SerializeField]
    [Tooltip(
        "Optional introduction controller from the bootstrap scene. " +
        "It is stopped before activating the first viewpoint."
    )]
    private StoryIntroMediaController introMediaController;

    [Header("Events")]

    [SerializeField]
    private UnityEvent navigationStarted;

    [SerializeField]
    private UnityEvent navigationCompleted;

    [SerializeField]
    private UnityEvent navigationFailed;

    private Coroutine navigationCoroutine;

    private string currentBranchId;
    private string currentBranchScenePath;
    private string currentViewpointId;

    private StoryViewpoint activeViewpoint;

    public StoryDefinition StoryDefinition => storyDefinition;
    public string CurrentBranchId => currentBranchId;
    public string CurrentBranchScenePath => currentBranchScenePath;
    public string CurrentViewpointId => currentViewpointId;
    public StoryViewpoint ActiveViewpoint => activeViewpoint;
    public bool IsNavigating => navigationCoroutine != null;

    private void Awake()
    {
        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDisable()
    {
        if (activeViewpoint != null)
        {
            activeViewpoint.Exit();
            activeViewpoint = null;
            currentViewpointId = string.Empty;
        }
    }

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

    public void NavigateTo(StoryNavigationRequest request)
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
            FindLoadedScene(destinationBranch.ScenePath);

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
                    $"Unity could not start loading branch scene " +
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
                $"No StoryViewpointRegistry was found in scene " +
                $"'{destinationScene.name}'.",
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
                $"'{destinationScene.name}' contains invalid or " +
                "duplicated IDs.",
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
                $"Viewpoint '{request.ViewpointId}' was not found in " +
                $"branch scene '{destinationScene.name}'.",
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

        if (rigMover == null)
        {
            rigMover =
                FindFirstObjectByType<StoryRigMover>();
        }

        if (rigMover == null)
        {
            Debug.LogError(
                "Navigation could not find a StoryRigMover.",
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

        if (introMediaController != null &&
            introMediaController.IsPlaying)
        {
            introMediaController.StopIntroduction();
        }

        StoryViewpoint previousViewpoint =
            activeViewpoint;

        if (previousViewpoint != null &&
            previousViewpoint != viewpoint)
        {
            previousViewpoint.Exit();
        }

        if (!rigMover.MoveTo(viewpoint.NavigationTarget))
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

        currentBranchId =
            destinationBranch.BranchId;

        currentBranchScenePath =
            destinationBranch.ScenePath;

        currentViewpointId =
            viewpoint.ViewpointId;

        activeViewpoint =
            viewpoint;

        SceneManager.SetActiveScene(
            destinationScene
        );

        activeViewpoint.Enter();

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
        if (string.IsNullOrWhiteSpace(scenePath))
        {
            return default;
        }

        string normalizedRequestedPath =
            NormalizePath(scenePath);

        for (int sceneIndex = 0;
             sceneIndex < SceneManager.sceneCount;
             sceneIndex++)
        {
            Scene loadedScene =
                SceneManager.GetSceneAt(sceneIndex);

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

    private void FailNavigation()
    {
        navigationCoroutine = null;
        navigationFailed?.Invoke();
    }
}