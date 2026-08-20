#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Editor utility that adds the ProgressDim overlay to the selected
/// StoryViewpointButton prefab and assigns the serialized reference.
/// </summary>
public static class StoryViewpointProgressPrefabSetup
{
    private const string TargetPath =
        "ThumbnailBorder/ThumbnailMask";

    private const string DimName =
        "ProgressDim";

    [MenuItem(
        "Tools/Immersive Storytelling/Add Progress Dim To Selected Viewpoint Prefab"
    )]
    private static void AddProgressDimToSelectedPrefab()
    {
        GameObject selected =
            Selection.activeObject as GameObject;

        if (selected == null ||
            !PrefabUtility.IsPartOfPrefabAsset(selected))
        {
            Debug.LogError(
                "Select the StoryViewpointButton prefab asset in the Project window."
            );

            return;
        }

        string assetPath =
            AssetDatabase.GetAssetPath(selected);

        GameObject prefabRoot =
            PrefabUtility.LoadPrefabContents(assetPath);

        try
        {
            StoryViewpointButton viewpointButton =
                prefabRoot.GetComponent<StoryViewpointButton>();

            if (viewpointButton == null)
            {
                Debug.LogError(
                    "The selected prefab root has no StoryViewpointButton component.",
                    selected
                );

                return;
            }

            Transform maskTransform =
                prefabRoot.transform.Find(TargetPath);

            if (maskTransform == null)
            {
                Debug.LogError(
                    $"The selected prefab does not contain '{TargetPath}'.",
                    selected
                );

                return;
            }

            Transform existingDim =
                maskTransform.Find(DimName);

            Image dimImage;

            if (existingDim == null)
            {
                GameObject dimObject =
                    new GameObject(
                        DimName,
                        typeof(RectTransform),
                        typeof(CanvasRenderer),
                        typeof(Image)
                    );

                RectTransform dimRect =
                    dimObject.GetComponent<RectTransform>();

                dimRect.SetParent(
                    maskTransform,
                    false
                );

                dimRect.anchorMin =
                    Vector2.zero;

                dimRect.anchorMax =
                    Vector2.one;

                dimRect.offsetMin =
                    Vector2.zero;

                dimRect.offsetMax =
                    Vector2.zero;

                dimRect.localScale =
                    Vector3.one;

                dimRect.SetAsLastSibling();

                dimImage =
                    dimObject.GetComponent<Image>();
            }
            else
            {
                dimImage =
                    existingDim.GetComponent<Image>();

                if (dimImage == null)
                {
                    dimImage =
                        existingDim.gameObject.AddComponent<Image>();
                }

                existingDim.SetAsLastSibling();
            }

            dimImage.color =
                Color.clear;

            dimImage.raycastTarget =
                false;

            SerializedObject serializedButton =
                new SerializedObject(viewpointButton);

            SerializedProperty progressDimProperty =
                serializedButton.FindProperty("progressDim");

            if (progressDimProperty == null)
            {
                Debug.LogError(
                    "StoryViewpointButton does not expose the expected " +
                    "serialized field 'progressDim'.",
                    selected
                );

                return;
            }

            progressDimProperty.objectReferenceValue =
                dimImage;

            serializedButton.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(
                prefabRoot,
                assetPath
            );

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "ProgressDim added and assigned successfully to " +
                $"'{selected.name}'.",
                selected
            );
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(
                prefabRoot
            );
        }
    }

    [MenuItem(
        "Tools/Immersive Storytelling/Add Progress Dim To Selected Viewpoint Prefab",
        true
    )]
    private static bool ValidateAddProgressDimToSelectedPrefab()
    {
        GameObject selected =
            Selection.activeObject as GameObject;

        return selected != null &&
               PrefabUtility.IsPartOfPrefabAsset(selected);
    }
}
#endif
