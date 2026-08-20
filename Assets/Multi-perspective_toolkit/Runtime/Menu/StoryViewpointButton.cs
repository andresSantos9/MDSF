using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects one generated radial-menu button with a branch and viewpoint.
///
/// The button displays the viewpoint thumbnail and title, delegates the
/// navigation request to StoryNavigationManager, and visualises the runtime
/// viewpoint progress using a semi-transparent overlay.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class StoryViewpointButton : MonoBehaviour
{
    [Header("UI")]

    [SerializeField]
    [Tooltip("Image component used to display the viewpoint thumbnail.")]
    private Image thumbnailImage;

    [SerializeField]
    [Tooltip("Optional sprite displayed when the viewpoint has no thumbnail assigned.")]
    private Sprite fallbackThumbnail;

    [SerializeField]
    [Tooltip("Text component used to display the viewpoint title.")]
    private TMP_Text titleText;

    [SerializeField]
    [Tooltip("Optional text component used to display the branch title.")]
    private TMP_Text branchText;

    [Header("Progress Visual")]

    [SerializeField]
    [Tooltip(
        "Semi-transparent Image placed over the thumbnail. " +
        "Expected hierarchy: ThumbnailBorder/ThumbnailMask/ProgressDim."
    )]
    private Image progressDim;

    [SerializeField]
    [Tooltip("Overlay color used after the viewpoint has been entered but not completed.")]
    private Color partialDimColor =
        new Color(0.45f, 0.45f, 0.45f, 0.4f);

    [SerializeField]
    [Tooltip("Overlay color used after the viewpoint has been completed.")]
    private Color completedDimColor =
        new Color(0.1f, 0.75f, 0.2f, 0.4f);

    private Button button;
    private StoryNavigationManager navigationManager;

    private string branchId;
    private string viewpointId;

    public bool HasProgressDim
    {
        get
        {
            ResolveProgressDim();
            return progressDim != null;
        }
    }

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OpenAssignedViewpoint);

        ResolveProgressDim();

        if (progressDim != null)
        {
            progressDim.raycastTarget = false;
        }
    }

    private void OnEnable()
    {
        SubscribeToProgressEvents();
        UpdateProgressVisual();
    }

    private void OnDisable()
    {
        UnsubscribeFromProgressEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeFromProgressEvents();

        if (button != null)
        {
            button.onClick.RemoveListener(OpenAssignedViewpoint);
        }
    }

    /// <summary>
    /// Assigns the destination and visual metadata represented by this button.
    /// </summary>
    public void Initialize(
        StoryNavigationManager manager,
        StoryBranch branch,
        StoryViewpointDefinition viewpoint)
    {
        if (navigationManager != manager)
        {
            UnsubscribeFromProgressEvents();
            navigationManager = manager;
            SubscribeToProgressEvents();
        }
        else
        {
            navigationManager = manager;
        }

        branchId = branch != null
            ? branch.BranchId
            : string.Empty;

        viewpointId = viewpoint != null
            ? viewpoint.ViewpointId
            : string.Empty;

        ResolveProgressDim();

        if (progressDim != null)
        {
            progressDim.raycastTarget = false;
        }

        UpdateTitle(viewpoint);
        UpdateBranchTitle(branch);
        UpdateThumbnail(viewpoint);
        UpdateInteractableState(branch, viewpoint);
        UpdateProgressVisual();
    }

    /// <summary>
    /// Requests navigation to the assigned branch and viewpoint.
    /// </summary>
    public void OpenAssignedViewpoint()
    {
        if (navigationManager == null)
        {
            navigationManager =
                FindFirstObjectByType<StoryNavigationManager>();

            SubscribeToProgressEvents();
        }

        if (navigationManager == null)
        {
            Debug.LogError(
                "No StoryNavigationManager was found.",
                this
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(branchId) ||
            string.IsNullOrWhiteSpace(viewpointId))
        {
            Debug.LogError(
                "This viewpoint button has no valid branch or viewpoint assigned.",
                this
            );

            return;
        }

        navigationManager.NavigateTo(
            branchId,
            viewpointId
        );
    }

    private void SubscribeToProgressEvents()
    {
        if (!Application.isPlaying ||
            navigationManager == null)
        {
            return;
        }

        navigationManager.ViewpointProgressChanged -=
            HandleViewpointProgressChanged;

        navigationManager.ViewpointProgressChanged +=
            HandleViewpointProgressChanged;
    }

    private void UnsubscribeFromProgressEvents()
    {
        if (navigationManager == null)
        {
            return;
        }

        navigationManager.ViewpointProgressChanged -=
            HandleViewpointProgressChanged;
    }

    private void HandleViewpointProgressChanged(
        string changedBranchId,
        string changedViewpointId,
        StoryViewpointProgress progress)
    {
        if (!string.Equals(
                branchId,
                changedBranchId,
                System.StringComparison.Ordinal) ||
            !string.Equals(
                viewpointId,
                changedViewpointId,
                System.StringComparison.Ordinal))
        {
            return;
        }

        ApplyProgressVisual(progress);
    }

    private void UpdateProgressVisual()
    {
        ResolveProgressDim();

        if (progressDim == null)
        {
            return;
        }

        StoryViewpointProgress progress =
            navigationManager != null
                ? navigationManager.GetViewpointProgress(
                    branchId,
                    viewpointId
                )
                : StoryViewpointProgress.NotVisited;

        ApplyProgressVisual(progress);
    }

    private void ApplyProgressVisual(
        StoryViewpointProgress progress)
    {
        if (progressDim == null)
        {
            return;
        }

        switch (progress)
        {
            case StoryViewpointProgress.Partial:
                progressDim.color = partialDimColor;
                break;

            case StoryViewpointProgress.Completed:
                progressDim.color = completedDimColor;
                break;

            default:
                progressDim.color = Color.clear;
                break;
        }
    }

    private void ResolveProgressDim()
    {
        if (progressDim != null)
        {
            return;
        }

        Transform expectedTransform =
            transform.Find(
                "ThumbnailBorder/ThumbnailMask/ProgressDim"
            );

        if (expectedTransform != null)
        {
            progressDim =
                expectedTransform.GetComponent<Image>();
        }
    }

    private void UpdateTitle(
        StoryViewpointDefinition viewpoint)
    {
        if (titleText == null)
        {
            return;
        }

        titleText.text = viewpoint != null &&
                         !string.IsNullOrWhiteSpace(viewpoint.DisplayTitle)
            ? viewpoint.DisplayTitle
            : "Unassigned viewpoint";
    }

    private void UpdateBranchTitle(
        StoryBranch branch)
    {
        if (branchText == null)
        {
            return;
        }

        branchText.text = branch != null
            ? branch.BranchTitle
            : string.Empty;
    }

    private void UpdateThumbnail(
        StoryViewpointDefinition viewpoint)
    {
        if (thumbnailImage == null)
        {
            return;
        }

        Sprite selectedThumbnail = viewpoint != null
            ? viewpoint.Thumbnail
            : null;

        if (selectedThumbnail == null)
        {
            selectedThumbnail = fallbackThumbnail;
        }

        thumbnailImage.sprite = selectedThumbnail;
        thumbnailImage.enabled = selectedThumbnail != null;

        if (selectedThumbnail != null)
        {
            thumbnailImage.preserveAspect = true;
        }
    }

    private void UpdateInteractableState(
        StoryBranch branch,
        StoryViewpointDefinition viewpoint)
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        button.interactable =
            navigationManager != null &&
            branch != null &&
            viewpoint != null &&
            !string.IsNullOrWhiteSpace(branchId) &&
            !string.IsNullOrWhiteSpace(viewpointId);
    }
}
