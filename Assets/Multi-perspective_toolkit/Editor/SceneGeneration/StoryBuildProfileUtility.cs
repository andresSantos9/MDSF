using System.Collections.Generic;
using System.Linq;
using UnityEditor;

/// <summary>
/// Adds generated branch scenes to the active Unity Build Profile.
/// </summary>
public static class StoryBuildProfileUtility
{
    public static void AddScenes(
        IEnumerable<string> scenePaths)
    {
        List<EditorBuildSettingsScene> buildScenes =
            EditorBuildSettings.scenes.ToList();

        HashSet<string> existingPaths =
            new HashSet<string>(
                buildScenes.Select(scene => scene.path)
            );

        foreach (string scenePath in scenePaths)
        {
            if (string.IsNullOrWhiteSpace(scenePath) ||
                existingPaths.Contains(scenePath))
            {
                continue;
            }

            buildScenes.Add(
                new EditorBuildSettingsScene(
                    scenePath,
                    true
                )
            );

            existingPaths.Add(scenePath);
        }

        EditorBuildSettings.scenes =
            buildScenes.ToArray();
    }
}
