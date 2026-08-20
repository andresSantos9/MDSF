using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Generates a radial menu from a StoryDefinition asset.
///
/// The shared story origin is represented by one central button.
///
/// Each story branch is represented as one radial direction.
/// Each viewpoint inside a branch is represented as one button positioned
/// progressively farther from the shared origin.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class StoryRadialMenuGenerator : MonoBehaviour
{
    private const string GeneratedRootName =
        "__GeneratedRadialMenu";

    private const string SharedOriginObjectName =
        "SharedOrigin";

    private const string UndoLabel =
        "Generate Story Radial Menu";

    [Header("Story")]

    [SerializeField]
    [Tooltip(
        "Story whose shared origin, branches and viewpoints are represented."
    )]
    private StoryDefinition story;

    [SerializeField]
    [Tooltip(
        "Navigation manager used by generated origin and viewpoint buttons."
    )]
    private StoryNavigationManager navigationManager;

    [Header("References")]

    [SerializeField]
    [Tooltip(
        "Container used as the center of the radial menu. " +
        "When empty, this object's RectTransform is used."
    )]
    private RectTransform contentRoot;

    [SerializeField]
    [Tooltip(
        "Prefab instantiated for every viewpoint. Its root must contain " +
        "RectTransform and StoryViewpointButton components."
    )]
    private GameObject itemPrefab;

    [SerializeField]
    [Tooltip(
        "Prefab instantiated at the center of the radial menu for the " +
        "shared story origin. Its root must contain RectTransform and " +
        "StoryOriginButton components."
    )]
    private GameObject originPrefab;

    [Header("Radial Layout")]

    [SerializeField]
    [Min(0f)]
    [Tooltip(
        "Distance between the shared origin and the first viewpoint button."
    )]
    private float initialRadius = 100f;

    [SerializeField]
    [Min(0f)]
    [Tooltip(
        "Additional distance between consecutive viewpoints " +
        "in the same branch."
    )]
    private float depthSpacing = 80f;

    [SerializeField]
    [Tooltip(
        "Angle of the first branch. 90 degrees points upwards."
    )]
    private float startAngleDegrees = 90f;

    [SerializeField]
    [Tooltip(
        "Distributes branches clockwise."
    )]
    private bool clockwise = true;

    [SerializeField]
    [Tooltip(
        "Rotates every viewpoint button according to its branch direction."
    )]
    private bool rotateItemsWithBranch;

    [Header("Branch Labels")]

    [SerializeField]
    [Tooltip(
        "Prefab used to display the branch title at the end of each radius. " +
        "Its root must contain RectTransform and StoryBranchLabel components."
    )]
    private GameObject branchLabelPrefab;

    [SerializeField]
    [Min(0f)]
    [Tooltip(
        "Additional distance between the last viewpoint button and the " +
        "branch label."
    )]
    private float branchLabelOffset = 60f;

    [SerializeField]
    [Tooltip(
        "Keeps branch labels horizontal instead of rotating them with " +
        "their radial direction."
    )]
    private bool keepBranchLabelsHorizontal = true;

    [Header("Runtime Behaviour")]

    [SerializeField]
    [Tooltip(
        "Generates the menu when entering Play Mode. Leave disabled when " +
        "the hierarchy was already generated in Edit Mode."
    )]
    private bool generateOnStart;

    public StoryDefinition Story =>
        story;

    public int BranchCount =>
        story != null
            ? story.BranchCount
            : 0;

    public int TotalViewpointCount =>
        story != null
            ? story.GetTotalViewpointCount()
            : 0;

    private void Start()
    {
        ResolveNavigationManager();

        if (generateOnStart)
        {
            Generate();
            return;
        }

        BindGeneratedButtons();
    }

    [ContextMenu("Generate Story Radial Menu")]
    public void Generate()
    {
        if (!ValidateConfiguration(
                out RectTransform root))
        {
            return;
        }

        ResolveNavigationManager();

        int undoGroup =
            BeginUndoGroup();

        ClearGenerated();

        RectTransform generatedRoot =
            CreateRectTransform(
                GeneratedRootName,
                root
            );

        CreateOriginButton(
            generatedRoot
        );

        float angularStep =
            360f / story.BranchCount;

        float directionSign =
            clockwise
                ? -1f
                : 1f;

        for (
            int branchIndex = 0;
            branchIndex < story.BranchCount;
            branchIndex++)
        {
            StoryBranch branch =
                story.GetBranch(
                    branchIndex
                );

            if (branch == null)
            {
                Debug.LogWarning(
                    $"Story branch {branchIndex} is null.",
                    story
                );

                continue;
            }

            RectTransform branchRoot =
                CreateRectTransform(
                    GetBranchObjectName(
                        branchIndex
                    ),
                    generatedRoot
                );

            float angleDegrees =
                startAngleDegrees +
                directionSign *
                angularStep *
                branchIndex;

            float angleRadians =
                angleDegrees *
                Mathf.Deg2Rad;

            Vector2 radialDirection =
                new Vector2(
                    Mathf.Cos(
                        angleRadians
                    ),
                    Mathf.Sin(
                        angleRadians
                    )
                );

            for (
                int viewpointIndex = 0;
                viewpointIndex < branch.ViewpointCount;
                viewpointIndex++)
            {
                StoryViewpointDefinition viewpoint =
                    branch.GetViewpoint(
                        viewpointIndex
                    );

                CreateViewpointButton(
                    branchRoot,
                    radialDirection,
                    angleDegrees,
                    viewpointIndex,
                    branch,
                    viewpoint
                );
            }

            CreateBranchLabel(
                branchRoot,
                radialDirection,
                angleDegrees,
                branch
            );
        }

        EndUndoGroup(
            undoGroup
        );

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorSceneManager.MarkSceneDirty(
                gameObject.scene
            );

            /*
             * Keep the Inspector attached to a stable object after
             * regenerating the menu.
             */
            Selection.activeGameObject =
                gameObject;
        }
#endif
    }

    [ContextMenu("Bind Generated Story Buttons")]
    public void BindGeneratedButtons()
    {
        if (story == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} has no " +
                "StoryDefinition assigned.",
                this
            );

            return;
        }

        ResolveNavigationManager();

        RectTransform root =
            GetContentRoot();

        if (root == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires " +
                "a valid RectTransform.",
                this
            );

            return;
        }

        Transform generatedRoot =
            root.Find(
                GeneratedRootName
            );

        if (generatedRoot == null)
        {
            return;
        }

        BindOriginButton(
            generatedRoot
        );

        for (
            int branchIndex = 0;
            branchIndex < story.BranchCount;
            branchIndex++)
        {
            StoryBranch branch =
                story.GetBranch(
                    branchIndex
                );

            if (branch == null)
            {
                continue;
            }

            Transform branchRoot =
                generatedRoot.Find(
                    GetBranchObjectName(
                        branchIndex
                    )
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
                int viewpointIndex = 0;
                viewpointIndex < branch.ViewpointCount;
                viewpointIndex++)
            {
                StoryViewpointDefinition viewpoint =
                    branch.GetViewpoint(
                        viewpointIndex
                    );

                Transform viewpointObject =
                    branchRoot.Find(
                        GetViewpointObjectName(
                            viewpointIndex
                        )
                    );

                if (viewpointObject == null)
                {
                    Debug.LogWarning(
                        "Generated viewpoint button " +
                        $"{branchIndex}:{viewpointIndex} was not found. " +
                        "Regenerate the radial menu.",
                        this
                    );

                    continue;
                }

                StoryViewpointButton viewpointButton =
                    viewpointObject
                        .GetComponent<StoryViewpointButton>();

                if (viewpointButton == null)
                {
                    Debug.LogError(
                        $"'{viewpointObject.name}' requires a " +
                        $"{nameof(StoryViewpointButton)} component.",
                        viewpointObject
                    );

                    continue;
                }

                viewpointButton.Initialize(
                    navigationManager,
                    branch,
                    viewpoint
                );
            }

            Transform branchLabelObject =
                branchRoot.Find(
                    GetBranchLabelObjectName()
                );

            if (branchLabelObject != null)
            {
                StoryBranchLabel branchLabel =
                    branchLabelObject
                        .GetComponent<StoryBranchLabel>();

                if (branchLabel != null)
                {
                    branchLabel.Initialize(
                        branch
                    );
                }
            }
        }
    }

    [ContextMenu("Clear Generated Story Menu")]
    public void ClearGenerated()
    {
        RectTransform root =
            GetContentRoot();

        if (root == null)
        {
            return;
        }

        Transform generatedRoot =
            root.Find(
                GeneratedRootName
            );

        if (generatedRoot == null)
        {
            return;
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            /*
             * If the Inspector is currently displaying an object that
             * belongs to the generated hierarchy, move the selection
             * back to this stable generator object before destroying it.
             */
            GameObject selectedObject =
                Selection.activeGameObject;

            if (selectedObject != null)
            {
                Transform selectedTransform =
                    selectedObject.transform;

                if (selectedTransform == generatedRoot ||
                    selectedTransform.IsChildOf(
                        generatedRoot))
                {
                    Selection.activeGameObject =
                        gameObject;
                }
            }

            Undo.DestroyObjectImmediate(
                generatedRoot.gameObject
            );

            EditorSceneManager.MarkSceneDirty(
                gameObject.scene
            );

            return;
        }
#endif

        generatedRoot.name =
            GeneratedRootName +
            "_PendingDestroy";

        generatedRoot.gameObject.SetActive(
            false
        );

        Destroy(
            generatedRoot.gameObject
        );
    }

    private void CreateOriginButton(
        RectTransform generatedRoot)
    {
        if (story.SharedOrigin == null)
        {
            Debug.LogError(
                $"Story '{story.name}' has no SharedOrigin definition.",
                story
            );

            return;
        }

        GameObject instance =
            InstantiateGeneratedPrefab(
                originPrefab,
                generatedRoot,
                "shared-origin button"
            );

        if (instance == null)
        {
            return;
        }

        RectTransform originRect =
            instance.transform as RectTransform;

        if (originRect == null)
        {
            Debug.LogError(
                $"The prefab '{originPrefab.name}' does not have a " +
                $"{nameof(RectTransform)} on its root object.",
                instance
            );

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        StoryOriginButton originButton =
            instance.GetComponent<StoryOriginButton>();

        if (originButton == null)
        {
            Debug.LogError(
                $"The prefab '{originPrefab.name}' requires a " +
                $"{nameof(StoryOriginButton)} component on its root.",
                instance
            );

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        instance.name =
            SharedOriginObjectName;

        originRect.anchorMin =
            new Vector2(
                0.5f,
                0.5f
            );

        originRect.anchorMax =
            new Vector2(
                0.5f,
                0.5f
            );

        originRect.pivot =
            new Vector2(
                0.5f,
                0.5f
            );

        originRect.anchoredPosition =
            Vector2.zero;

        originRect.localRotation =
            Quaternion.identity;

        originRect.localScale =
            Vector3.one;

        originButton.Initialize(
            navigationManager,
            story.SharedOrigin
        );

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(
                originButton
            );

            EditorUtility.SetDirty(
                instance
            );
        }
#endif
    }

    private void BindOriginButton(
        Transform generatedRoot)
    {
        if (generatedRoot == null ||
            story.SharedOrigin == null)
        {
            return;
        }

        Transform originObject =
            generatedRoot.Find(
                SharedOriginObjectName
            );

        if (originObject == null)
        {
            Debug.LogWarning(
                "The generated Shared Origin button was not found. " +
                "Regenerate the radial menu.",
                this
            );

            return;
        }

        StoryOriginButton originButton =
            originObject
                .GetComponent<StoryOriginButton>();

        if (originButton == null)
        {
            Debug.LogError(
                $"'{originObject.name}' requires a " +
                $"{nameof(StoryOriginButton)} component.",
                originObject
            );

            return;
        }

        originButton.Initialize(
            navigationManager,
            story.SharedOrigin
        );
    }

    private void CreateViewpointButton(
        RectTransform branchRoot,
        Vector2 radialDirection,
        float branchAngleDegrees,
        int viewpointIndex,
        StoryBranch branch,
        StoryViewpointDefinition viewpoint)
    {
        GameObject instance =
            InstantiateGeneratedPrefab(
                itemPrefab,
                branchRoot,
                "viewpoint button"
            );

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

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        StoryViewpointButton viewpointButton =
            instance.GetComponent<StoryViewpointButton>();

        if (viewpointButton == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(StoryViewpointButton)} component on its root.",
                instance
            );

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        float distance =
            initialRadius +
            viewpointIndex *
            depthSpacing;

        instance.name =
            GetViewpointObjectName(
                viewpointIndex
            );

        itemRect.anchorMin =
            new Vector2(
                0.5f,
                0.5f
            );

        itemRect.anchorMax =
            new Vector2(
                0.5f,
                0.5f
            );

        itemRect.pivot =
            new Vector2(
                0.5f,
                0.5f
            );

        itemRect.anchoredPosition =
            radialDirection *
            distance;

        itemRect.localScale =
            Vector3.one;

        itemRect.localRotation =
            rotateItemsWithBranch
                ? Quaternion.Euler(
                    0f,
                    0f,
                    branchAngleDegrees - 90f
                )
                : Quaternion.identity;

        viewpointButton.Initialize(
            navigationManager,
            branch,
            viewpoint
        );

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(
                viewpointButton
            );

            EditorUtility.SetDirty(
                instance
            );
        }
#endif
    }

    private void CreateBranchLabel(
        RectTransform branchRoot,
        Vector2 radialDirection,
        float branchAngleDegrees,
        StoryBranch branch)
    {
        if (branchLabelPrefab == null ||
            branch == null)
        {
            return;
        }

        GameObject instance =
            InstantiateGeneratedPrefab(
                branchLabelPrefab,
                branchRoot,
                "branch label"
            );

        if (instance == null)
        {
            return;
        }

        RectTransform labelRect =
            instance.transform as RectTransform;

        if (labelRect == null)
        {
            Debug.LogError(
                $"The prefab '{branchLabelPrefab.name}' does not have a " +
                $"{nameof(RectTransform)} on its root object.",
                instance
            );

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        StoryBranchLabel branchLabel =
            instance.GetComponent<StoryBranchLabel>();

        if (branchLabel == null)
        {
            Debug.LogError(
                $"The prefab '{branchLabelPrefab.name}' requires a " +
                $"{nameof(StoryBranchLabel)} component on its root.",
                instance
            );

            DestroyGeneratedObject(
                instance
            );

            return;
        }

        float labelDistance =
            initialRadius +
            branch.ViewpointCount *
            depthSpacing +
            branchLabelOffset;

        instance.name =
            GetBranchLabelObjectName();

        labelRect.anchorMin =
            new Vector2(
                0.5f,
                0.5f
            );

        labelRect.anchorMax =
            new Vector2(
                0.5f,
                0.5f
            );

        labelRect.pivot =
            new Vector2(
                0.5f,
                0.5f
            );

        labelRect.anchoredPosition =
            radialDirection *
            labelDistance;

        labelRect.localScale =
            Vector3.one;

        labelRect.localRotation =
            keepBranchLabelsHorizontal
                ? Quaternion.identity
                : Quaternion.Euler(
                    0f,
                    0f,
                    branchAngleDegrees - 90f
                );

        branchLabel.Initialize(
            branch
        );

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(
                branchLabel
            );

            EditorUtility.SetDirty(
                instance
            );
        }
#endif
    }

    private bool ValidateConfiguration(
        out RectTransform root)
    {
        root =
            GetContentRoot();

        if (root == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires " +
                "a valid RectTransform.",
                this
            );

            return false;
        }

        if (story == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires " +
                "a StoryDefinition.",
                this
            );

            return false;
        }

        if (story.SharedOrigin == null)
        {
            Debug.LogError(
                $"Story '{story.name}' does not contain a Shared Origin.",
                story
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

        if (originPrefab == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires an " +
                "origin prefab.",
                this
            );

            return false;
        }

        if (originPrefab.GetComponent<RectTransform>() == null)
        {
            Debug.LogError(
                $"The origin prefab '{originPrefab.name}' requires a " +
                $"{nameof(RectTransform)} on its root.",
                originPrefab
            );

            return false;
        }

        if (originPrefab.GetComponent<StoryOriginButton>() == null)
        {
            Debug.LogError(
                $"The origin prefab '{originPrefab.name}' requires a " +
                $"{nameof(StoryOriginButton)} component on its root.",
                originPrefab
            );

            return false;
        }

        if (itemPrefab == null)
        {
            Debug.LogError(
                $"{nameof(StoryRadialMenuGenerator)} requires an " +
                "item prefab.",
                this
            );

            return false;
        }

        if (itemPrefab.GetComponent<RectTransform>() == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(RectTransform)} on its root.",
                itemPrefab
            );

            return false;
        }

        StoryViewpointButton itemViewpointButton =
            itemPrefab.GetComponent<StoryViewpointButton>();

        if (itemViewpointButton == null)
        {
            Debug.LogError(
                $"The prefab '{itemPrefab.name}' requires a " +
                $"{nameof(StoryViewpointButton)} component on its root.",
                itemPrefab
            );

            return false;
        }

        if (!itemViewpointButton.HasProgressDim)
        {
            Debug.LogWarning(
                $"The prefab '{itemPrefab.name}' has no ProgressDim Image. " +
                "Expected hierarchy: " +
                "ThumbnailBorder/ThumbnailMask/ProgressDim. " +
                "The menu will still generate, but viewpoint progress " +
                "will not be visible.",
                itemPrefab
            );
        }

        if (branchLabelPrefab != null)
        {
            if (branchLabelPrefab.GetComponent<RectTransform>() == null)
            {
                Debug.LogError(
                    $"The prefab '{branchLabelPrefab.name}' requires a " +
                    $"{nameof(RectTransform)} on its root.",
                    branchLabelPrefab
                );

                return false;
            }

            if (branchLabelPrefab.GetComponent<StoryBranchLabel>() == null)
            {
                Debug.LogError(
                    $"The prefab '{branchLabelPrefab.name}' requires a " +
                    $"{nameof(StoryBranchLabel)} component on its root.",
                    branchLabelPrefab
                );

                return false;
            }
        }

        return true;
    }

    private void ResolveNavigationManager()
    {
        if (navigationManager != null)
        {
            return;
        }

        navigationManager =
            FindFirstObjectByType<StoryNavigationManager>();
    }

    private GameObject InstantiateGeneratedPrefab(
        GameObject prefab,
        RectTransform parent,
        string objectDescription)
    {
        if (prefab == null)
        {
            return null;
        }

        GameObject instance;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (PrefabUtility.IsPartOfPrefabAsset(
                    prefab))
            {
                instance =
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        gameObject.scene
                    ) as GameObject;
            }
            else
            {
                instance =
                    Instantiate(
                        prefab
                    );
            }

            if (instance == null)
            {
                Debug.LogError(
                    $"The {objectDescription} could not be instantiated.",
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
            prefab,
            parent,
            false
        );
    }

    private RectTransform CreateRectTransform(
        string objectName,
        RectTransform parent)
    {
        GameObject newObject =
            new GameObject(
                objectName,
                typeof(RectTransform)
            );

        newObject.layer =
            gameObject.layer;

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

        ConfigureCenteredRect(
            rectTransform
        );

        return rectTransform;
    }

    private static void ConfigureCenteredRect(
        RectTransform rectTransform)
    {
        rectTransform.anchorMin =
            new Vector2(
                0.5f,
                0.5f
            );

        rectTransform.anchorMax =
            new Vector2(
                0.5f,
                0.5f
            );

        rectTransform.pivot =
            new Vector2(
                0.5f,
                0.5f
            );

        rectTransform.anchoredPosition =
            Vector2.zero;

        rectTransform.sizeDelta =
            Vector2.zero;

        rectTransform.localRotation =
            Quaternion.identity;

        rectTransform.localScale =
            Vector3.one;
    }

    private RectTransform GetContentRoot()
    {
        if (contentRoot != null)
        {
            return contentRoot;
        }

        return transform as RectTransform;
    }

    private static string GetBranchObjectName(
        int branchIndex)
    {
        return $"Branch_{branchIndex:00}";
    }

    private static string GetViewpointObjectName(
        int viewpointIndex)
    {
        return $"Viewpoint_{viewpointIndex:00}";
    }

    private static string GetBranchLabelObjectName()
    {
        return "BranchLabel";
    }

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
            Undo.DestroyObjectImmediate(
                target
            );

            return;
        }
#endif

        Object.Destroy(
            target
        );
    }
}