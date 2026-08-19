using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects the central radial-menu button with the shared story origin.
/// </summary>
[RequireComponent(typeof(Button))]
public sealed class StoryOriginButton : MonoBehaviour
{
    [Header("UI")]

    [SerializeField]
    [Tooltip("Text component used to display the shared-origin title.")]
    private TMP_Text titleText;

    [SerializeField]
    [Tooltip(
        "Image used to display the shared-origin thumbnail. " +
        "When empty, the component attempts to resolve it automatically."
    )]
    private Image thumbnailImage;

    private Button button;

    private StoryNavigationManager navigationManager;
    private StoryOriginDefinition originDefinition;

    private void Awake()
    {
        ResolveReferences();

        if (button != null)
        {
            button.onClick.AddListener(
                NavigateToOrigin
            );
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(
                NavigateToOrigin
            );
        }
    }

    /// <summary>
    /// Connects this button with the shared-origin definition
    /// and updates its visual representation.
    /// </summary>
    public void Initialize(
        StoryNavigationManager manager,
        StoryOriginDefinition origin)
    {
        navigationManager = manager;
        originDefinition = origin;

        ResolveReferences();

        UpdateVisuals();
        UpdateInteractableState();
    }

    /// <summary>
    /// Updates the title and thumbnail from the StoryOriginDefinition.
    /// </summary>
    private void UpdateVisuals()
    {
        if (titleText != null)
        {
            titleText.text =
                originDefinition != null &&
                !string.IsNullOrWhiteSpace(
                    originDefinition.Title)
                    ? originDefinition.Title
                    : "Shared Origin";
        }

        if (thumbnailImage == null)
        {
            Debug.LogWarning(
                $"{nameof(StoryOriginButton)} on '{name}' " +
                "could not find an Image for the origin thumbnail.",
                this
            );

            return;
        }

        Sprite thumbnail =
            originDefinition != null
                ? originDefinition.Thumbnail
                : null;

        thumbnailImage.sprite =
            thumbnail;

        thumbnailImage.enabled =
            thumbnail != null;

        if (thumbnail == null)
        {
            Debug.LogWarning(
                "The Shared Origin has no thumbnail assigned.",
                this
            );
        }
    }

    private void UpdateInteractableState()
    {
        if (button == null)
        {
            return;
        }

        button.interactable =
            navigationManager != null &&
            originDefinition != null &&
            originDefinition.HasSceneReference;
    }

    private void NavigateToOrigin()
    {
        if (navigationManager == null)
        {
            Debug.LogError(
                $"{nameof(StoryOriginButton)} has no " +
                $"{nameof(StoryNavigationManager)} assigned.",
                this
            );

            return;
        }

        navigationManager.NavigateToOrigin();
    }

    /// <summary>
    /// Resolves UI references both in Edit Mode and at runtime.
    /// </summary>
    private void ResolveReferences()
    {
        if (button == null)
        {
            button =
                GetComponent<Button>();
        }

        if (titleText == null)
        {
            titleText =
                GetComponentInChildren<TMP_Text>(
                    true
                );
        }

        if (thumbnailImage == null)
        {
            ResolveThumbnailImage();
        }
    }

    /// <summary>
    /// Attempts to locate the Image used as the thumbnail.
    ///
    /// Priority:
    /// 1. Child named "Thumbnail".
    /// 2. Button target graphic when it is an Image.
    /// 3. Image on this GameObject.
    /// 4. First Image found in children.
    /// </summary>
    private void ResolveThumbnailImage()
    {
        Transform thumbnailTransform =
            transform.Find("Thumbnail");

        if (thumbnailTransform != null)
        {
            thumbnailImage =
                thumbnailTransform.GetComponent<Image>();

            if (thumbnailImage != null)
            {
                return;
            }
        }

        if (button != null &&
            button.targetGraphic is Image targetImage)
        {
            thumbnailImage =
                targetImage;

            return;
        }

        thumbnailImage =
            GetComponent<Image>();

        if (thumbnailImage != null)
        {
            return;
        }

        thumbnailImage =
            GetComponentInChildren<Image>(
                true
            );
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        ResolveReferences();
    }

#endif
}