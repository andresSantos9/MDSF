using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Generates a radial hierarchy of UI elements.
///
/// The layout is divided into branches. Each branch contains the same
/// number of items, positioned at increasing distances from the center.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class RadialMenuGenerator : MonoBehaviour
{
    private const string GeneratedRootName = "__GeneratedRadialMenu";
    private const string UndoLabel = "Generate Radial Menu";

    [Header("References")]

    [SerializeField]
    [Tooltip("Container used as the center of the radial menu.")]
    private RectTransform contentRoot;

    [SerializeField]
    [Tooltip("Prefab instantiated for every radial menu item.")]
    private GameObject itemPrefab;

    [Header("Generation")]

    [SerializeField]
    [Min(1)]
    [Tooltip("Number of radial directions.")]
    private int branchCount = 4;

    [SerializeField]
    [Min(1)]
    [Tooltip("Number of depth levels generated in every branch.")]
    private int itemsPerBranch = 3;

    [Header("Layout")]

    [SerializeField]
    [Min(0f)]
    [Tooltip("Distance between the center and the first item of each branch.")]
    private float initialRadius = 100f;

    [SerializeField]
    [Min(0f)]
    [Tooltip("Additional distance between consecutive items in a branch.")]
    private float depthSpacing = 80f;

    [SerializeField]
    [Tooltip("Angle of the first branch. 90 degrees points upwards.")]
    private float startAngleDegrees = 90f;

    [SerializeField]
    [Tooltip("Distributes branches clockwise when enabled.")]
    private bool clockwise = true;

    [SerializeField]
    [Tooltip("Rotates each item so that it follows its branch direction.")]
    private bool rotateItemsWithBranch;

    public int BranchCount => branchCount;

    public int ItemsPerBranch => itemsPerBranch;

    public int TotalItemCount =>
        Mathf.Max(1, branchCount) *
        Mathf.Max(1, itemsPerBranch);

    /// <summary>
    /// Removes the previous generated hierarchy and creates a new radial menu.
    ///
    /// This method can be called both in Edit Mode and Play Mode.
    /// </summary>
    public void Generate()
    {
        RectTransform root = GetContentRoot();

        if (root == null)
        {
            Debug.LogError(
                $"{nameof(RadialMenuGenerator)} requires a valid RectTransform.",
                this
            );

            return;
        }

        if (itemPrefab == null)
        {
            Debug.LogError(
                $"{nameof(RadialMenuGenerator)} requires an item prefab.",
                this
            );

            return;
        }

        /*
         * In Edit Mode, all creation and deletion operations are grouped
         * into a single Undo operation.
         */
#if UNITY_EDITOR
        int undoGroup = -1;

        if (!Application.isPlaying)
        {
            Undo.IncrementCurrentGroup();

            undoGroup = Undo.GetCurrentGroup();

            Undo.SetCurrentGroupName(UndoLabel);
        }
#endif

        ClearGenerated();

        RectTransform generatedRoot = CreateRectTransform(
            GeneratedRootName,
            root
        );

        int safeBranchCount = Mathf.Max(1, branchCount);
        int safeItemsPerBranch = Mathf.Max(1, itemsPerBranch);

        float angularStep = 360f / safeBranchCount;
        float directionSign = clockwise ? -1f : 1f;

        for (
            int branchIndex = 0;
            branchIndex < safeBranchCount;
            branchIndex++
        )
        {
            /*
             * Each branch gets its own container. This makes the generated
             * hierarchy easier to inspect and manipulate.
             */
            RectTransform branchRoot = CreateRectTransform(
                $"Branch_{branchIndex:00}",
                generatedRoot
            );

            float angleDegrees =
                startAngleDegrees +
                directionSign * angularStep * branchIndex;

            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            Vector2 radialDirection = new Vector2(
                Mathf.Cos(angleRadians),
                Mathf.Sin(angleRadians)
            );

            for (
                int itemIndex = 0;
                itemIndex < safeItemsPerBranch;
                itemIndex++
            )
            {
                CreateItem(
                    branchRoot,
                    radialDirection,
                    angleDegrees,
                    branchIndex,
                    itemIndex
                );
            }
        }

#if UNITY_EDITOR
        if (!Application.isPlaying && undoGroup >= 0)
        {
            Undo.CollapseUndoOperations(undoGroup);
        }
#endif
    }

    /// <summary>
    /// Removes the hierarchy created by the generator.
    /// </summary>
    public void ClearGenerated()
    {
        RectTransform root = GetContentRoot();

        if (root == null)
        {
            return;
        }

        Transform generatedRoot = root.Find(GeneratedRootName);

        if (generatedRoot == null)
        {
            return;
        }

#if UNITY_EDITOR
        /*
         * Undo.DestroyObjectImmediate must be used in Edit Mode so that
         * deleting the generated hierarchy can be reverted with Ctrl+Z.
         */
        if (!Application.isPlaying)
        {
            Undo.DestroyObjectImmediate(generatedRoot.gameObject);
            return;
        }
#endif

        /*
         * Destroy removes the object at the end of the frame.
         * Disabling it first prevents the old hierarchy from remaining
         * visible during the current frame.
         */
        generatedRoot.gameObject.SetActive(false);
        Destroy(generatedRoot.gameObject);
    }

    /// <summary>
    /// Instantiates and positions one item inside a branch.
    /// </summary>
    private void CreateItem(
        RectTransform branchRoot,
        Vector2 radialDirection,
        float branchAngleDegrees,
        int branchIndex,
        int itemIndex)
    {
        GameObject instance = InstantiateItem(branchRoot);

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

        /*
         * The first item is placed at initialRadius.
         * Every subsequent item is moved further away by depthSpacing.
         */
        float distance =
            initialRadius +
            itemIndex * depthSpacing;

        instance.name =
            $"Item_B{branchIndex:00}_D{itemIndex:00}";

        /*
         * Fixed center anchors ensure that anchoredPosition is calculated
         * relative to the center of the radial menu.
         */
        itemRect.anchorMin = new Vector2(0.5f, 0.5f);
        itemRect.anchorMax = new Vector2(0.5f, 0.5f);

        itemRect.anchoredPosition =
            radialDirection * distance;

        itemRect.localScale = Vector3.one;

        /*
         * UI elements remain upright by default.
         * When enabled, they rotate according to their branch angle.
         */
        itemRect.localRotation = rotateItemsWithBranch
            ? Quaternion.Euler(
                0f,
                0f,
                branchAngleDegrees - 90f
            )
            : Quaternion.identity;
    }

    /// <summary>
    /// Instantiates the configured prefab.
    ///
    /// In Edit Mode, PrefabUtility is used when possible to preserve
    /// the prefab connection. In Play Mode, regular Instantiate is used.
    /// </summary>
    private GameObject InstantiateItem(RectTransform parent)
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
                 * This fallback also permits using a scene object as
                 * the source, although using a prefab asset is preferable.
                 */
                instance = Instantiate(itemPrefab);
            }

            if (instance == null)
            {
                Debug.LogError(
                    "The radial menu item could not be instantiated.",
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

        instance = Instantiate(
            itemPrefab,
            parent,
            false
        );

        return instance;
    }

    /// <summary>
    /// Creates a centered RectTransform container.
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
            rectTransform.SetParent(parent, false);
        }

        ConfigureCenteredRect(rectTransform);

        return rectTransform;
    }

    /// <summary>
    /// Configures a RectTransform as a zero-sized container located
    /// at the center of its parent.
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
    /// Returns the explicitly assigned content root, or this object's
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
    /// Deletes an invalid generated object using the appropriate API
    /// depending on whether Unity is in Edit Mode or Play Mode.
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

        Destroy(target);
    }
}