using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Generates all Unity scenes required by a selected StoryDefinition.
///
/// A story contains:
/// - One shared origin scene.
/// - One Unity scene for every narrative branch.
///
/// Existing scenes are never overwritten. When a scene already exists at the
/// expected path, it is reused and assigned to the corresponding story data.
/// </summary>
public static class StorySceneGenerator
{
    private const string MenuPath =
        "Assets/Create/Immersive Storytelling/Generate Story Scenes";

    private const string DefaultRootFolder =
        "Assets/Multi-perspective_toolkit/Scenes/Stories";

    private const string SharedOriginSceneName =
        "SharedOrigin";

    private enum SceneGenerationResult
    {
        Created,
        Reused,
        Invalid
    }

    [MenuItem(MenuPath, false, 20)]
    private static void GenerateSelectedStoryScenes()
    {
        StoryDefinition story =
            Selection.activeObject as StoryDefinition;

        if (story == null)
        {
            EditorUtility.DisplayDialog(
                "Generate Story Scenes",
                "Select a StoryDefinition asset in the Project window.",
                "OK"
            );

            return;
        }

        if (story.BranchCount == 0)
        {
            EditorUtility.DisplayDialog(
                "Generate Story Scenes",
                "The selected StoryDefinition has no branches.",
                "OK"
            );

            return;
        }

        string storyFolderName =
            StorySceneGenerationUtility.ToSafeName(
                string.IsNullOrWhiteSpace(story.StoryId)
                    ? story.name
                    : story.StoryId
            );

        string suggestedFolder =
            $"{DefaultRootFolder}/{storyFolderName}";

        string destinationFolder =
            StorySceneGenerationUtility.SelectAssetFolder(
                "Select the folder for the generated story scenes",
                suggestedFolder
            );

        if (string.IsNullOrWhiteSpace(destinationFolder))
        {
            return;
        }

        bool addToBuildProfile =
            EditorUtility.DisplayDialog(
                "Build Profile",
                "Add generated and reused story scenes to the active " +
                "Build Profile?",
                "Add scenes",
                "Do not add"
            );

        Generate(
            story,
            destinationFolder,
            addToBuildProfile
        );
    }

    [MenuItem(MenuPath, true)]
    private static bool ValidateGenerateSelectedStoryScenes()
    {
        return Selection.activeObject is StoryDefinition;
    }

    /// <summary>
    /// Generates the shared-origin scene followed by all branch scenes.
    /// </summary>
    private static void Generate(
        StoryDefinition story,
        string destinationFolder,
        bool addToBuildProfile)
    {
        StorySceneGenerationUtility.EnsureAssetFolderExists(
            destinationFolder
        );

        int createdCount = 0;
        int reusedCount = 0;
        int invalidCount = 0;

        List<string> scenePaths =
            new List<string>();

        Scene previousActiveScene =
            EditorSceneManager.GetActiveScene();

        try
        {
            /*
             * Generate the shared, least-focalised origin first.
             */
            SceneGenerationResult originResult =
                GenerateSharedOriginScene(
                    story,
                    destinationFolder,
                    scenePaths
                );

            CountResult(
                originResult,
                ref createdCount,
                ref reusedCount,
                ref invalidCount
            );

            /*
             * Generate one Unity scene for every perspectival branch.
             */
            for (
                int branchIndex = 0;
                branchIndex < story.BranchCount;
                branchIndex++)
            {
                StoryBranch branch =
                    story.GetBranch(branchIndex);

                if (branch == null)
                {
                    invalidCount++;
                    continue;
                }

                SceneGenerationResult branchResult =
                    GenerateBranchScene(
                        story,
                        branch,
                        branchIndex,
                        destinationFolder,
                        scenePaths
                    );

                CountResult(
                    branchResult,
                    ref createdCount,
                    ref reusedCount,
                    ref invalidCount
                );
            }
        }
        finally
        {
            /*
             * Restore the scene that was active before generation.
             */
            if (previousActiveScene.IsValid() &&
                previousActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(
                    previousActiveScene
                );
            }
        }

        EditorUtility.SetDirty(story);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (addToBuildProfile)
        {
            StoryBuildProfileUtility.AddScenes(
                scenePaths
            );
        }

        Selection.activeObject = story;
        EditorGUIUtility.PingObject(story);

        EditorUtility.DisplayDialog(
            "Story Scene Generation Complete",
            $"Created: {createdCount}\n" +
            $"Reused: {reusedCount}\n" +
            $"Invalid: {invalidCount}\n\n" +
            $"Destination:\n{destinationFolder}",
            "OK"
        );
    }

    /// <summary>
    /// Generates or reuses the shared-origin scene.
    /// </summary>
    private static SceneGenerationResult GenerateSharedOriginScene(
        StoryDefinition story,
        string destinationFolder,
        List<string> scenePaths)
    {
        if (story.SharedOrigin == null)
        {
            Debug.LogError(
                $"Story '{story.name}' has no SharedOrigin definition.",
                story
            );

            return SceneGenerationResult.Invalid;
        }

        string scenePath =
            $"{destinationFolder}/{SharedOriginSceneName}.unity";

        SceneAsset existingScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                scenePath
            );

        /*
         * Never overwrite an existing origin scene.
         */
        if (existingScene != null)
        {
            story.SharedOrigin.SetScene(
                existingScene
            );

            AddScenePathIfMissing(
                scenePaths,
                scenePath
            );

            return SceneGenerationResult.Reused;
        }

        Scene newScene =
            EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Additive
            );

        SceneManager.SetActiveScene(
            newScene
        );

        CreateSharedOriginSceneSkeleton();

        bool saved =
            EditorSceneManager.SaveScene(
                newScene,
                scenePath
            );

        EditorSceneManager.CloseScene(
            newScene,
            true
        );

        if (!saved)
        {
            Debug.LogError(
                $"Could not save shared-origin scene at '{scenePath}'."
            );

            return SceneGenerationResult.Invalid;
        }

        SceneAsset createdScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                scenePath
            );

        if (createdScene == null)
        {
            Debug.LogError(
                "The shared-origin scene was saved but could not be " +
                $"loaded as an asset: '{scenePath}'."
            );

            return SceneGenerationResult.Invalid;
        }

        story.SharedOrigin.SetScene(
            createdScene
        );

        AddScenePathIfMissing(
            scenePaths,
            scenePath
        );

        return SceneGenerationResult.Created;
    }

    /// <summary>
    /// Generates or reuses one branch scene.
    /// </summary>
    private static SceneGenerationResult GenerateBranchScene(
        StoryDefinition story,
        StoryBranch branch,
        int branchIndex,
        string destinationFolder,
        List<string> scenePaths)
    {
        string sceneName =
            GetBranchSceneName(
                branch,
                branchIndex
            );

        string scenePath =
            $"{destinationFolder}/{sceneName}.unity";

        SceneAsset existingScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                scenePath
            );

        /*
         * Never overwrite an existing branch scene.
         */
        if (existingScene != null)
        {
            branch.SetScene(
                existingScene
            );

            AddScenePathIfMissing(
                scenePaths,
                scenePath
            );

            return SceneGenerationResult.Reused;
        }

        Scene newScene =
            EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Additive
            );

        SceneManager.SetActiveScene(
            newScene
        );

        CreateBranchSceneSkeleton(
            story,
            branch
        );

        bool saved =
            EditorSceneManager.SaveScene(
                newScene,
                scenePath
            );

        EditorSceneManager.CloseScene(
            newScene,
            true
        );

        if (!saved)
        {
            Debug.LogError(
                $"Could not save branch scene at '{scenePath}'."
            );

            return SceneGenerationResult.Invalid;
        }

        SceneAsset createdScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                scenePath
            );

        if (createdScene == null)
        {
            Debug.LogError(
                "The branch scene was saved but could not be loaded " +
                $"as an asset: '{scenePath}'."
            );

            return SceneGenerationResult.Invalid;
        }

        branch.SetScene(
            createdScene
        );

        AddScenePathIfMissing(
            scenePaths,
            scenePath
        );

        return SceneGenerationResult.Created;
    }

    /// <summary>
    /// Returns a safe Unity scene name for a story branch.
    /// </summary>
    private static string GetBranchSceneName(
        StoryBranch branch,
        int branchIndex)
    {
        string sourceName =
            !string.IsNullOrWhiteSpace(branch.BranchId)
                ? branch.BranchId
                : branch.BranchTitle;

        if (string.IsNullOrWhiteSpace(sourceName))
        {
            sourceName =
                $"Branch_{branchIndex:00}";
        }

        return StorySceneGenerationUtility.ToSafeName(
            sourceName
        );
    }

    /// <summary>
    /// Creates the initial hierarchy of the shared-origin scene.
    ///
    /// The origin contains no StoryViewpointRegistry because it does not
    /// belong to a perspective and is not represented as a viewpoint.
    /// </summary>
    private static void CreateSharedOriginSceneSkeleton()
    {
        GameObject root =
            new GameObject("SharedOrigin");

        CreateChild(
            root.transform,
            "Environment"
        );

        CreateChild(
            root.transform,
            "StoryContent"
        );

        CreateChild(
            root.transform,
            "Lighting"
        );

        CreateChild(
            root.transform,
            "Audio"
        );

        GameObject originAnchor =
            CreateChild(
            root.transform,
            "OriginAnchor"
            );

        originAnchor.AddComponent<StoryOriginAnchor>();
    }

    /// <summary>
    /// Creates the initial hierarchy of a perspectival branch scene.
    /// </summary>
    private static void CreateBranchSceneSkeleton(
        StoryDefinition story,
        StoryBranch branch)
    {
        GameObject root =
            new GameObject("BranchScene");

        CreateChild(
            root.transform,
            "Environment"
        );

        CreateChild(
            root.transform,
            "StoryContent"
        );

        CreateChild(
            root.transform,
            "Lighting"
        );

        CreateChild(
            root.transform,
            "Audio"
        );

        GameObject viewpoints =
            CreateChild(
                root.transform,
                "Viewpoints"
            );

        StoryViewpointRegistry registry =
            viewpoints.AddComponent<StoryViewpointRegistry>();

        GameObject metadataObject =
            CreateChild(
                root.transform,
                "SceneMetadata"
            );

        BranchSceneMetadata metadata =
            metadataObject.AddComponent<BranchSceneMetadata>();

        metadata.Configure(
            story.StoryId,
            branch.BranchId
        );

        /*
         * Viewpoints are intentionally not created from the
         * ScriptableObject. Authors place StoryViewpoint components
         * manually inside each branch scene.
         */
        _ = registry;
    }

    /// <summary>
    /// Creates a child GameObject using a local identity transform.
    /// </summary>
    private static GameObject CreateChild(
        Transform parent,
        string objectName)
    {
        GameObject child =
            new GameObject(objectName);

        child.transform.SetParent(
            parent,
            false
        );

        return child;
    }

    /// <summary>
    /// Adds a scene path while preventing duplicate Build Profile entries.
    /// </summary>
    private static void AddScenePathIfMissing(
        List<string> scenePaths,
        string scenePath)
    {
        if (scenePaths == null ||
            string.IsNullOrWhiteSpace(scenePath))
        {
            return;
        }

        if (!scenePaths.Contains(scenePath))
        {
            scenePaths.Add(scenePath);
        }
    }

    /// <summary>
    /// Updates the generation summary counters.
    /// </summary>
    private static void CountResult(
        SceneGenerationResult result,
        ref int createdCount,
        ref int reusedCount,
        ref int invalidCount)
    {
        switch (result)
        {
            case SceneGenerationResult.Created:
                createdCount++;
                break;

            case SceneGenerationResult.Reused:
                reusedCount++;
                break;

            case SceneGenerationResult.Invalid:
                invalidCount++;
                break;
        }
    }
}