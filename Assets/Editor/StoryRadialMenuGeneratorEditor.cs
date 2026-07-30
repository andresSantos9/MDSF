using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom Inspector for StoryRadialMenuGenerator.
///
/// This implementation deliberately avoids accessing serializedObject
/// inside OnEnable because Unity can temporarily provide invalid targets
/// while entering or exiting Play Mode.
/// </summary>
[CustomEditor(typeof(StoryRadialMenuGenerator))]
[CanEditMultipleObjects]
public sealed class StoryRadialMenuGeneratorEditor : Editor
{
    /// <summary>
    /// Draws the default serialized fields and the menu-generation actions.
    /// </summary>
    public override void OnInspectorGUI()
    {
        /*
         * During Play Mode transitions, Unity can temporarily preserve
         * an Editor instance whose inspected target has already been
         * destroyed or reloaded.
         */
        if (!HasValidTargets())
        {
            return;
        }

        /*
         * Use Unity's standard Inspector for the serialized fields.
         * This avoids maintaining cached SerializedProperty references.
         */
        DrawDefaultInspector();

        EditorGUILayout.Space(12f);

        StoryRadialMenuGenerator generator =
            target as StoryRadialMenuGenerator;

        if (generator == null)
        {
            return;
        }

        DrawStorySummary(generator);

        EditorGUILayout.Space(8f);

        DrawActionButtons(generator);
    }

    /// <summary>
    /// Verifies that Unity has provided valid inspected objects.
    /// </summary>
    private bool HasValidTargets()
    {
        if (targets == null || targets.Length == 0)
        {
            return false;
        }

        foreach (Object inspectedTarget in targets)
        {
            /*
             * Unity overloads the null comparison for destroyed objects.
             */
            if (inspectedTarget == null)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Displays a short summary of the assigned story.
    /// </summary>
    private static void DrawStorySummary(
        StoryRadialMenuGenerator generator)
    {
        StoryDefinition story = generator.Story;

        if (story == null)
        {
            EditorGUILayout.HelpBox(
                "Assign a StoryDefinition before generating the radial menu.",
                MessageType.Warning
            );

            return;
        }

        string storyTitle =
            string.IsNullOrWhiteSpace(story.StoryTitle)
                ? story.name
                : story.StoryTitle;

        EditorGUILayout.HelpBox(
            $"Story: {storyTitle}\n" +
            $"Branches: {generator.BranchCount}\n" +
            $"Narrative scenes: {generator.TotalSceneCount}",
            MessageType.Info
        );

        if (generator.BranchCount == 0)
        {
            EditorGUILayout.HelpBox(
                "The assigned StoryDefinition contains no branches.",
                MessageType.Warning
            );
        }
        else if (generator.TotalSceneCount == 0)
        {
            EditorGUILayout.HelpBox(
                "The assigned StoryDefinition contains no narrative scenes.",
                MessageType.Warning
            );
        }
    }

    /// <summary>
    /// Draws buttons for generating, binding and clearing the menu.
    /// </summary>
    private static void DrawActionButtons(
        StoryRadialMenuGenerator generator)
    {
        bool canGenerate =
            generator.Story != null &&
            generator.BranchCount > 0 &&
            generator.TotalSceneCount > 0;

        using (new EditorGUI.DisabledScope(!canGenerate))
        {
            string buttonLabel =
                generator.TotalSceneCount > 0
                    ? $"Generate {generator.TotalSceneCount} Story Scene Buttons"
                    : "Generate Story Scene Buttons";

            if (GUILayout.Button(
                buttonLabel,
                GUILayout.Height(36f)
            ))
            {
                generator.Generate();
            }
        }

        using (
            new EditorGUI.DisabledScope(
                generator.Story == null
            )
        )
        {
            if (GUILayout.Button(
                "Bind Generated Story Buttons",
                GUILayout.Height(26f)
            ))
            {
                generator.BindGeneratedButtons();
            }
        }

        if (GUILayout.Button(
            "Clear Generated Story Menu",
            GUILayout.Height(26f)
        ))
        {
            generator.ClearGenerated();
        }
    }
}