using TMPro;
using UnityEngine;

/// <summary>
/// Displays the title of one story branch in the radial menu.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryBranchLabel : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Text component used to display the branch title.")]
    private TMP_Text titleText;

    /// <summary>
    /// Assigns the branch represented by this label.
    /// </summary>
    public void Initialize(StoryBranch branch)
    {
        string branchTitle =
            branch != null &&
            !string.IsNullOrWhiteSpace(branch.BranchTitle)
                ? branch.BranchTitle
                : "Unnamed branch";

        SetTitle(branchTitle);
    }

    /// <summary>
    /// Assigns the displayed title directly.
    /// </summary>
    public void SetTitle(string value)
    {
        if (titleText == null)
        {
            titleText = GetComponentInChildren<TMP_Text>(true);
        }

        if (titleText != null)
        {
            titleText.text = value;
        }
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        if (titleText == null)
        {
            titleText = GetComponentInChildren<TMP_Text>(true);
        }
    }

#endif
}