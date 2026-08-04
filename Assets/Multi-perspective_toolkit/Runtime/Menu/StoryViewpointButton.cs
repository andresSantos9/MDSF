using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects one generated radial-menu button with a branch and viewpoint.
///
/// The button displays the viewpoint thumbnail and title, then delegates the
/// navigation request to StoryNavigationManager.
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

    private Button button;
    private StoryNavigationManager navigationManager;

    private string branchId;
    private string viewpointId;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OpenAssignedViewpoint);
    }

    private void OnDestroy()
    {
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
        navigationManager = manager;

        branchId = branch != null
            ? branch.BranchId
            : string.Empty;

        viewpointId = viewpoint != null
            ? viewpoint.ViewpointId
            : string.Empty;

        UpdateTitle(viewpoint);
        UpdateBranchTitle(branch);
        UpdateThumbnail(viewpoint);
        UpdateInteractableState(branch, viewpoint);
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
