using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Connects a generated radial button with one narrative story scene.
/// </summary>
[RequireComponent(typeof(Button))]
public sealed class StorySceneButton : MonoBehaviour
{
    [Header("UI")]

    [SerializeField]
    [Tooltip("Text component used to display the narrative scene title.")]
    private TMP_Text titleText;

    private Button button;
    private StoryScene storyScene;

    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(OpenAssignedScene);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OpenAssignedScene);
        }
    }

    /// <summary>
    /// Assigns the narrative scene represented by this button.
    /// </summary>
    public void Initialize(StoryScene scene)
    {
        storyScene = scene;

        if (titleText != null)
        {
            titleText.text = storyScene != null
                ? storyScene.DisplayTitle
                : "Unassigned scene";
        }

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        button.interactable =
            storyScene != null &&
            !string.IsNullOrWhiteSpace(storyScene.ScenePath);
    }

    /// <summary>
    /// Loads the Unity scene associated with the assigned narrative scene.
    /// </summary>
    private void OpenAssignedScene()
    {
        if (storyScene == null)
        {
            Debug.LogWarning(
                "This radial button has no story scene assigned.",
                this
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(storyScene.ScenePath))
        {
            Debug.LogError(
                $"Story scene '{storyScene.DisplayTitle}' has no Unity scene.",
                this
            );

            return;
        }

        SceneManager.LoadSceneAsync(
            storyScene.ScenePath,
            LoadSceneMode.Single
        );
    }
}