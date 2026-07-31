using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Shared Editor utilities used by branch-scene generation tools.
/// </summary>
public static class StorySceneGenerationUtility
{
    /// <summary>
    /// Converts a story or branch identifier into a safe asset name.
    /// </summary>
    public static string ToSafeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Unnamed";
        }

        string result = value.Trim();

        foreach (char invalidCharacter in
                 Path.GetInvalidFileNameChars())
        {
            result = result.Replace(
                invalidCharacter,
                '_'
            );
        }

        result = result
            .Replace(" ", "_")
            .Replace("-", "_");

        while (result.Contains("__"))
        {
            result = result.Replace("__", "_");
        }

        result = result.Trim('_');

        return string.IsNullOrWhiteSpace(result)
            ? "Unnamed"
            : result;
    }

    /// <summary>
    /// Opens a folder picker and returns an Assets-relative folder path.
    /// Returns null when cancelled or when the folder is outside Assets.
    /// </summary>
    public static string SelectAssetFolder(
        string title,
        string suggestedAssetFolder)
    {
        EnsureAssetFolderExists(
            suggestedAssetFolder
        );

        string suggestedAbsoluteFolder =
            AssetPathToAbsolutePath(
                suggestedAssetFolder
            );

        string selectedAbsoluteFolder =
            EditorUtility.OpenFolderPanel(
                title,
                suggestedAbsoluteFolder,
                string.Empty
            );

        if (string.IsNullOrWhiteSpace(
                selectedAbsoluteFolder))
        {
            return null;
        }

        string projectRoot =
            Path.GetFullPath(
                Path.Combine(
                    Application.dataPath,
                    ".."
                )
            ).Replace("\\", "/");

        string selectedPath =
            Path.GetFullPath(
                selectedAbsoluteFolder
            ).Replace("\\", "/");

        if (!selectedPath.StartsWith(projectRoot))
        {
            EditorUtility.DisplayDialog(
                "Invalid Folder",
                "Select a folder inside the current Unity project.",
                "OK"
            );

            return null;
        }

        string relativePath =
            selectedPath
                .Substring(projectRoot.Length)
                .TrimStart('/');

        if (!relativePath.StartsWith("Assets"))
        {
            EditorUtility.DisplayDialog(
                "Invalid Folder",
                "Select a folder inside Assets.",
                "OK"
            );

            return null;
        }

        return relativePath;
    }

    /// <summary>
    /// Recursively creates an Assets-relative folder.
    /// </summary>
    public static void EnsureAssetFolderExists(
        string assetFolder)
    {
        assetFolder =
            assetFolder.Replace("\\", "/");

        if (AssetDatabase.IsValidFolder(assetFolder))
        {
            return;
        }

        string parentFolder =
            Path.GetDirectoryName(assetFolder)
                ?.Replace("\\", "/");

        string folderName =
            Path.GetFileName(assetFolder);

        if (string.IsNullOrWhiteSpace(parentFolder))
        {
            throw new DirectoryNotFoundException(
                $"Invalid asset folder: '{assetFolder}'."
            );
        }

        if (!AssetDatabase.IsValidFolder(parentFolder))
        {
            EnsureAssetFolderExists(parentFolder);
        }

        AssetDatabase.CreateFolder(
            parentFolder,
            folderName
        );
    }

    private static string AssetPathToAbsolutePath(
        string assetPath)
    {
        string projectRoot =
            Path.GetFullPath(
                Path.Combine(
                    Application.dataPath,
                    ".."
                )
            );

        return Path.GetFullPath(
            Path.Combine(
                projectRoot,
                assetPath
            )
        );
    }
}
