using UnityEngine;

/// <summary>
/// Temporary component used to test StoryNavigationManager.
/// Remove it once the navigation flow has been validated.
/// </summary>
public sealed class StoryNavigationTest : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private StoryNavigationManager navigationManager;

    [Header("Test Destination")]

    [SerializeField]
    private string branchId = "citizens";

    [SerializeField]
    private string viewpointId = "street";

    [Header("Execution")]

    [SerializeField]
    private bool navigateOnStart = true;

    private void Start()
    {
        if (navigateOnStart)
        {
            Navigate();
        }
    }

    /// <summary>
    /// Sends the configured branch and viewpoint to the navigation manager.
    /// This method can also be connected to a Unity UI Button.
    /// </summary>
    public void Navigate()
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

        if (string.IsNullOrWhiteSpace(branchId))
        {
            Debug.LogError(
                "The test Branch ID is empty.",
                this
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(viewpointId))
        {
            Debug.LogError(
                "The test Viewpoint ID is empty.",
                this
            );

            return;
        }

        Debug.Log(
            $"Testing navigation to branch '{branchId}', " +
            $"viewpoint '{viewpointId}'.",
            this
        );

        navigationManager.NavigateTo(
            branchId,
            viewpointId
        );
    }
}