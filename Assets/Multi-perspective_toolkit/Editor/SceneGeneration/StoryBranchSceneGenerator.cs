using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Generates one Unity scene for every branch in a selected StoryDefinition.
///
/// Existing scenes are never overwritten. When a scene already exists at the
/// expected path, it is reused and assigned to the corresponding branch.
/// </summary>
public static class StoryBranchSceneGenerator
{
    private const string MenuPath =
        "Assets/Create/Immersive Storytelling/Generate Branch Scenes";

    private const string DefaultRootFolder =
        "Assets/Multi-perspective_toolkit/Scenes/Stories";

    [MenuItem(MenuPath, false, 20)]
    private static void GenerateSelectedStoryScenes()
    {
        StoryDefinition story =
            Selection.activeObject as StoryDefinition;

        if (story == null)
        {
            EditorUtility.DisplayDialog(
                "Generate Branch Scenes",
                "Select a StoryDefinition asset in the Project window.",
                "OK"
            );

            return;
        }

        if (story.BranchCount == 0)
        {
            EditorUtility.DisplayDialog(
                "Generate Branch Scenes",
                "The selected StoryDefinition has no branches.",
                "OK"
            );

            return;
        }

        string storyFolderName = StorySceneGenerationUtility.ToSafeName(
            string.IsNullOrWhiteSpace(story.StoryId)
                ? story.name
                : story.StoryId
        );

        string suggestedFolder =
            $"{DefaultRootFolder}/{storyFolderName}";

        string destinationFolder =
            StorySceneGenerationUtility.SelectAssetFolder(
                "Select the folder for the generated branch scenes",
                suggestedFolder
            );

        if (string.IsNullOrWhiteSpace(destinationFolder))
        {
            return;
        }

        bool addToBuildProfile = EditorUtility.DisplayDialog(
            "Build Profile",
            "Add generated and reused branch scenes to the active " +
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

        List<string> scenePaths = new List<string>();

        Scene previousActiveScene =
            EditorSceneManager.GetActiveScene();

        try
        {
            for (int branchIndex = 0;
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

                string sceneName = GetSceneName(
                    branch,
                    branchIndex
                );

                string scenePath =
                    $"{destinationFolder}/{sceneName}.unity";

                SceneAsset existingScene =
                    AssetDatabase.LoadAssetAtPath<SceneAsset>(
                        scenePath
                    );

                if (existingScene != null)
                {
                    branch.SetScene(existingScene);
                    scenePaths.Add(scenePath);
                    reusedCount++;
                    continue;
                }

                Scene newScene =
                    EditorSceneManager.NewScene(
                        NewSceneSetup.EmptyScene,
                        NewSceneMode.Additive
                    );

                SceneManager.SetActiveScene(newScene);

                CreateSceneSkeleton(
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

                    invalidCount++;
                    continue;
                }

                SceneAsset createdScene =
                    AssetDatabase.LoadAssetAtPath<SceneAsset>(
                        scenePath
                    );

                if (createdScene == null)
                {
                    Debug.LogError(
                        $"The scene was saved but could not be loaded " +
                        $"as an asset: '{scenePath}'."
                    );

                    invalidCount++;
                    continue;
                }

                branch.SetScene(createdScene);
                scenePaths.Add(scenePath);
                createdCount++;
            }
        }
        finally
        {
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
            StoryBuildProfileUtility.AddScenes(scenePaths);
        }

        Selection.activeObject = story;
        EditorGUIUtility.PingObject(story);

        EditorUtility.DisplayDialog(
            "Branch Scene Generation Complete",
            $"Created: {createdCount}\n" +
            $"Reused: {reusedCount}\n" +
            $"Invalid: {invalidCount}\n\n" +
            $"Destination:\n{destinationFolder}",
            "OK"
        );
    }

    private static string GetSceneName(
        StoryBranch branch,
        int branchIndex)
    {
        string sourceName =
            !string.IsNullOrWhiteSpace(branch.BranchId)
                ? branch.BranchId
                : branch.BranchTitle;

        if (string.IsNullOrWhiteSpace(sourceName))
        {
            sourceName = $"Branch_{branchIndex:00}";
        }

        return StorySceneGenerationUtility.ToSafeName(
            sourceName
        );
    }

    private static void CreateSceneSkeleton(
        StoryDefinition story,
        StoryBranch branch)
    {
        GameObject root =
            new GameObject("BranchScene");

        CreateChild(root.transform, "Environment");
        CreateChild(root.transform, "StoryContent");
        CreateChild(root.transform, "Lighting");
        CreateChild(root.transform, "Audio");

        GameObject viewpoints =
            CreateChild(root.transform, "Viewpoints");

        StoryViewpointRegistry registry =
            viewpoints.AddComponent<StoryViewpointRegistry>();

        GameObject metadataObject =
            CreateChild(root.transform, "SceneMetadata");

        BranchSceneMetadata metadata =
            metadataObject.AddComponent<BranchSceneMetadata>();

        metadata.Configure(
            story.StoryId,
            branch.BranchId
        );

        /*
         * Viewpoints are not created from the ScriptableObject.
         * Authors place StoryViewpoint components manually in this scene.
         */
        _ = registry;
    }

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
}
