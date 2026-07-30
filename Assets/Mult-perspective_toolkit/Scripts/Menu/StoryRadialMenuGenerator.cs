using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Generates a radial menu from a StoryDefinition asset.
///
/// Each story branch is represented as one radial direction.
/// Each StoryScene inside a branch is represented as one button positioned
/// progressively farther from the center.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class StoryRadialMenuGenerator : MonoBehaviour
{
    private const string GeneratedRootName = "__GeneratedRadialMenu";
    private const string UndoLabel = "Generate Story Radial Menu";

    [Header("Story")]

    [SerializeField]
    [Tooltip("Story whose branches and scenes will be represented by the radial menu.")]
    private StoryDefinition story;

    [Header("References")]

    [SerializeField]
    [Tooltip(
        "Container used as the center of the radial menu. " +
        "When empty, this object's RectTransform is used."
    )]
    private RectTransform contentRoot;

    [SerializeField]
    [Tooltip(
        "Prefab instantiated for every story scene. " +
        "Its root must contain RectTransform and StorySceneButton components."
    )]
    private GameObject itemPrefab;

    [Header("Radial Layout")]

    [SerializeField]
    [Min(0f)]
    [Tooltip("Distance between the center and the first scene button.")]
    private float initialRadius = 100f;

    [SerializeField]
    [Min(0f)]
    [Tooltip("Additional distance between consecutive scenes in the same branch.")]
    private float depthSpacing = 80f;

    [SerializeField]
    [Tooltip("Angle of the first story branch. 90 degrees points upwards.")]
    private float startAngleDegrees = 90f;

    [SerializeField]
    [Tooltip("Distributes the story branches clockwise.")]
    private bool clockwise = true;

    [SerializeField]
    [Tooltip("Rotates every button according to its branch direction.")]
    private bool rotateItemsWithBranch;

    [Header("Runtime Behaviour")]

    [SerializeField]
    [Tooltip(
        "Generates the complete menu when entering Play Mode. " +
        "Leave disabled when the hierarchy was already generated in Edit Mode."
    )]
    private bool generateOnStart;

    /// <summary>
    /// Story currently assigned to the generator.
    /// </summary>
    public StoryDefinition Story => story;

    /// <summary>
    /// Number of perspectives or narrative branches in the assigned story.
    /// </summary>
    public int BranchCount =>
        story != null
            ? story.BranchCount
            : 0;

    /// <summary>
    /// Total number of narrative scenes across all branches.
    /// </summary>
    public int TotalSceneCount =>
        story != null
            ? story.GetTotalSceneCount()
            : 0;

    /// <summary>
    /// Reconnects buttons generated in Edit Mode with their StoryScene data
    /// after entering Play Mode.
    ///
    /// This is necessary because StorySceneButton.Initialize stores its
    /// runtime reference when the application starts.
    /// </summary>
    private void Start()
    {
        if (generateOnStart)
        {
            Generate();
            return;
        }

        BindGeneratedButtons();
    }

    /// <summary>
    /// Removes the previous generated hierarchy and creates the complete
    /// radial menu from the assigned StoryDefinition.
    ///
    /// This method can be executed in both Edit Mode and Play Mode.
    /// </summary>
    [ContextMenu("Generate Story Radial Menu")]
    public void Generate()
    {
        if (!ValidateConfiguration(out RectTransform root))
        {
            return;
        }

#if UNITY_EDITOR
        /*
         * Ensure that the editor-only SceneAsset references have been copied
         * into their runtime-safe scene paths before generating the buttons.
         */
        if (!Application.isPlaying)
        {
            bool storyChanged = story.SynchronizeScenePaths();

            if (storyChanged)
            {
                EditorUtility.SetDirty(story);
            }
        }
#endif

        int undoGroup = BeginUndoGroup();

        ClearGenerated();

        RectTransform generatedRoot = CreateRectTransform(
            GeneratedRootName,
            root
        );

        float angularStep = 360f / story.BranchCount;
        float directionSign = clockwise ? -1f : 1f;

        for (
            int branchIndex = 0;
            branchIndex < story.BranchCount;
            branchIndex++
        )
        {
            StoryBranch branch = story.GetBranch(branchIndex);

            /*
             * A branch container is always created so that branch indexes
             * remain stable, even when a branch entry is temporarily empty.
             */
            RectTransform branchRoot = CreateRectTransform(
                GetBranchObjectName(branchIndex),
                generatedRoot
            );

            float angleDegrees =
                startAngleDegrees +
                directionSign * angularStep * branchIndex;

            float angleRadians =
                angleDegrees * Mathf.Deg2Rad;

            Vector2 radialDirection = new Vector2(
                Mathf.Cos(angleRadians),
                Mathf.Sin(angleRadians)
            );

            if (branch == null)
            {
                Debug.LogWarning(
                    $"Story branch {branchIndex} is null.",
                    story
                );

                continue;
            }

            for (
                int sceneIndex = 0;
                sceneIndex < branch.SceneCount;
                sceneIndex++
            )
            {
                StoryScene storyScene =
                    branch.GetScene(sceneIndex);

                CreateSceneButton(
                    branchRoot,
                    radialDirection,
                    angleDegrees,
                    branchIndex,
                    sceneIndex,
                    storyScene
                );
            }
        }

        EndUndoGroup(undoGroup);

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            /*
             * Explicitly mark the scene as modified so that Unity prompts
             * the user to save the generated hierarchy.
             */
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif
    }

    /// <summary>
    /// Reassigns the StoryScene data to an already generated hierarchy.
    ///
    /// This method is called automatically when Play Mode starts. It can also
    /// be called manually if the story asset has changed without modifying
    /// the number or order of its scenes.
    /// </summary>
    [ContextMenu("Bind Generated Story Buttons")]
    public void BindGeneratedButtons()
    {
        if (story == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} has no StoryDefinition assigned.",
                this
            );

            return;
        }

        RectTransform root = GetContentRoot();

        if (root == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires a valid RectTransform.",
                this
            );

            return;
        }

        Transform generatedRoot =
            root.Find(GeneratedRootName);

        if (generatedRoot == null)
        {
            /*
             * No warning is emitted here because this is valid when
             * Generate On Start is enabled or the menu has not been created.
             */
            return;
        }

        for (
            int branchIndex = 0;
            branchIndex < story.BranchCount;
            branchIndex++
        )
        {
            StoryBranch branch =
                story.GetBranch(branchIndex);

            if (branch == null)
            {
                continue;
            }

            Transform branchRoot = generatedRoot.Find(
                GetBranchObjectName(branchIndex)
            );

            if (branchRoot == null)
            {
                Debug.LogWarning(
                    $"Generated branch {branchIndex} was not found. " +
                    "Regenerate the radial menu.",
                    this
                );

                continue;
            }

            for (
                int sceneIndex = 0;
                sceneIndex < branch.SceneCount;
                sceneIndex++
            )
            {
                StoryScene storyScene =
                    branch.GetScene(sceneIndex);

                Transform sceneObject = branchRoot.Find(
                    GetSceneObjectName(sceneIndex)
                );

                if (sceneObject == null)
                {
                    Debug.LogWarning(
                        $"Generated scene button {branchIndex}:{sceneIndex} " +
                        "was not found. Regenerate the radial menu.",
                        this
                    );

                    continue;
                }

                StorySceneButton storySceneButton =
                    sceneObject.GetComponent<StorySceneButton>();

                if (storySceneButton == null)
                {
                    Debug.LogError(
                        $"'{sceneObject.name}' requires a " +
                        $"{nameof(StorySceneButton)} component.",
                        sceneObject
                    );

                    continue;
                }

                storySceneButton.Initialize(storyScene);
            }
        }
    }

    /// <summary>
    /// Removes the hierarchy previously created by this generator.
    /// </summary>
    [ContextMenu("Clear Generated Story Menu")]
    public void ClearGenerated()
    {
        RectTransform root = GetContentRoot();

        if (root == null)
        {
            return;
        }

        Transform generatedRoot =
            root.Find(GeneratedRootName);

        if (generatedRoot == null)
        {
            return;
        }

#if UNITY_EDITOR
        /*
         * In Edit Mode, use Unity's Undo system so the deletion can
         * be reverted with Ctrl+Z or Command+Z.
         */
        if (!Application.isPlaying)
        {
            Undo.DestroyObjectImmediate(
                generatedRoot.gameObject
            );

            EditorSceneManager.MarkSceneDirty(
                gameObject.scene
            );

            return;
        }
#endif

        /*
         * Runtime destruction occurs at the end of the frame.
         * Renaming and disabling the hierarchy prevents it from interfering
         * with a new generation during the same frame.
         */
        generatedRoot.name =
            GeneratedRootName + "_PendingDestroy";

        generatedRoot.gameObject.SetActive(false);

        Destroy(generatedRoot.gameObject);
    }

    /// <summary>
    /// Instantiates, positions and initializes one button representing
    /// a narrative scene.
    /// </summary>
    private void CreateSceneButton(
        RectTransform branchRoot,
        Vector2 radialDirection,
        float branchAngleDegrees,
        int branchIndex,
        int sceneIndex,
        StoryScene storyScene)
    {
        GameObject instance =
            InstantiateItem(branchRoot);

        if (instance == null)
        {
            return;
        }

        RectTransform itemRect =
            instance.transform as RectTransform;

        if (itemRect == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' does not have a " +
                $"{nameof(RectTransform)} on its root object.",
                instance
            );

            DestroyGeneratedObject(instance);
            return;
        }

        StorySceneButton storySceneButton =
            instance.GetComponent<StorySceneButton>();

        if (storySceneButton == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(StorySceneButton)} component on its root object.",
                instance
            );

            DestroyGeneratedObject(instance);
            return;
        }

        /*
         * Scene order inside the branch determines radial depth.
         *
         * The scene at index zero is closest to the center. Subsequent
         * scenes are positioned progressively farther away.
         */
        float distance =
            initialRadius +
            sceneIndex * depthSpacing;

        instance.name =
            GetSceneObjectName(sceneIndex);

        itemRect.anchorMin =
            new Vector2(0.5f, 0.5f);

        itemRect.anchorMax =
            new Vector2(0.5f, 0.5f);

        itemRect.anchoredPosition =
            radialDirection * distance;

        itemRect.localScale =
            Vector3.one;

        itemRect.localRotation = rotateItemsWithBranch
            ? Quaternion.Euler(
                0f,
                0f,
                branchAngleDegrees - 90f
            )
            : Quaternion.identity;

        /*
         * Initialize sets the button title, interactable state and runtime
         * StoryScene reference.
         *
         * A null StoryScene produces a disabled placeholder button.
         */
        storySceneButton.Initialize(storyScene);

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(storySceneButton);
            EditorUtility.SetDirty(instance);
        }
#endif
    }

    /// <summary>
    /// Verifies that all required references and components are available
    /// before deleting or generating anything.
    /// </summary>
    private bool ValidateConfiguration(
        out RectTransform root)
    {
        root = GetContentRoot();

        if (root == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires a valid RectTransform.",
                this
            );

            return false;
        }

        if (story == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires a StoryDefinition.",
                this
            );

            return false;
        }

        if (story.BranchCount == 0)
        {
            Debug.LogError(
                $"Story '{story.name}' does not contain any branches.",
                story
            );

            return false;
        }

        if (itemPrefab == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires an item prefab.",
                this
            );

            return false;
        }

        if (itemPrefab.GetComponent<RectTransform>() == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(RectTransform)} on its root object.",
                itemPrefab
            );

            return false;
        }

        if (itemPrefab.GetComponent<StorySceneButton>() == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(StorySceneButton)} component on its root object.",
                itemPrefab
            );

            return false;
        }

        return true;
    }

    /// <summary>
    /// Instantiates the configured scene-button prefab.
    ///
    /// PrefabUtility is used in Edit Mode to preserve the connection with
    /// the original prefab asset. Runtime generation uses Instantiate.
    /// </summary>
    private GameObject InstantiateItem(
        RectTransform parent)
    {
        GameObject instance;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (PrefabUtility.IsPartOfPrefabAsset(itemPrefab))
            {
                instance = PrefabUtility.InstantiatePrefab(
                    itemPrefab,
                    gameObject.scene
                ) as GameObject;
            }
            else
            {
                /*
                 * A scene object is accepted as a fallback, but using a
                 * prefab asset from the Project window is preferable.
                 */
                instance = Instantiate(itemPrefab);
            }

            if (instance == null)
            {
                Debug.LogError(
                    "The story-scene button could not be instantiated.",
                    this
                );

                return null;
            }

            Undo.RegisterCreatedObjectUndo(
                instance,
                UndoLabel
            );

            Undo.SetTransformParent(
                instance.transform,
                parent,
                UndoLabel
            );

            return instance;
        }
#endif

        return Instantiate(
            itemPrefab,
            parent,
            false
        );
    }

    /// <summary>
    /// Creates an empty centered RectTransform used as a hierarchy container.
    /// </summary>
    private RectTransform CreateRectTransform(
        string objectName,
        RectTransform parent)
    {
        GameObject newObject = new GameObject(
            objectName,
            typeof(RectTransform)
        );

        newObject.layer = gameObject.layer;

        RectTransform rectTransform =
            newObject.GetComponent<RectTransform>();

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                newObject,
                UndoLabel
            );

            Undo.SetTransformParent(
                rectTransform,
                parent,
                UndoLabel
            );
        }
        else
#endif
        {
            rectTransform.SetParent(
                parent,
                false
            );
        }

        ConfigureCenteredRect(rectTransform);

        return rectTransform;
    }

    /// <summary>
    /// Configures a RectTransform as a zero-sized container located at
    /// the center of its parent.
    /// </summary>
    private static void ConfigureCenteredRect(
        RectTransform rectTransform)
    {
        rectTransform.anchorMin =
            new Vector2(0.5f, 0.5f);

        rectTransform.anchorMax =
            new Vector2(0.5f, 0.5f);

        rectTransform.pivot =
            new Vector2(0.5f, 0.5f);

        rectTransform.anchoredPosition =
            Vector2.zero;

        rectTransform.sizeDelta =
            Vector2.zero;

        rectTransform.localRotation =
            Quaternion.identity;

        rectTransform.localScale =
            Vector3.one;
    }

    /// <summary>
    /// Returns the explicitly assigned content root or this object's
    /// RectTransform when no external root has been assigned.
    /// </summary>
    private RectTransform GetContentRoot()
    {
        if (contentRoot != null)
        {
            return contentRoot;
        }

        return transform as RectTransform;
    }

    /// <summary>
    /// Returns the deterministic hierarchy name used for a branch.
    /// </summary>
    private static string GetBranchObjectName(
        int branchIndex)
    {
        return $"Branch_{branchIndex:00}";
    }

    /// <summary>
    /// Returns the deterministic hierarchy name used for a narrative scene.
    ///
    /// Stable names are required so buttons generated in Edit Mode can be
    /// rebound to their StoryScene data when Play Mode starts.
    /// </summary>
    private static string GetSceneObjectName(
        int sceneIndex)
    {
        return $"Scene_{sceneIndex:00}";
    }

    /// <summary>
    /// Starts a grouped Unity Undo operation in Edit Mode.
    /// </summary>
    private static int BeginUndoGroup()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.IncrementCurrentGroup();

            int undoGroup =
                Undo.GetCurrentGroup();

            Undo.SetCurrentGroupName(
                UndoLabel
            );

            return undoGroup;
        }
#endif

        return -1;
    }

    /// <summary>
    /// Collapses all editor generation operations into one Undo action.
    /// </summary>
    private static void EndUndoGroup(
        int undoGroup)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying &&
            undoGroup >= 0)
        {
            Undo.CollapseUndoOperations(
                undoGroup
            );
        }
#endif
    }

    /// <summary>
    /// Deletes an invalid generated object using the correct API for the
    /// current Unity execution mode.
    /// </summary>
    private static void DestroyGeneratedObject(
        GameObject target)
    {
        if (target == null)
        {
            return;
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.DestroyObjectImmediate(target);
            return;
        }
#endif

        UnityEngine.Object.Destroy(target);
    }
}