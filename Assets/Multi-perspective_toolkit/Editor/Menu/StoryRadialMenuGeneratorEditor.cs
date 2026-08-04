using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(StoryRadialMenuGenerator))]
[CanEditMultipleObjects]
public sealed class StoryRadialMenuGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawDefaultInspector();
        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space(10f);
        DrawStorySummary();
        DrawGenerationControls();
    }

    private void DrawStorySummary()
    {
        if (targets.Length != 1)
        {
            EditorGUILayout.HelpBox(
                "Story summary is unavailable while editing multiple generators.",
                MessageType.Info
            );
            return;
        }

        StoryRadialMenuGenerator generator =
            target as StoryRadialMenuGenerator;

        if (generator == null)
        {
            return;
        }

        EditorGUILayout.LabelField(
            "Story Summary",
            EditorStyles.boldLabel
        );

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            StoryDefinition story = generator.Story;

            if (story == null)
            {
                EditorGUILayout.HelpBox(
                    "Assign a StoryDefinition to generate the radial menu.",
                    MessageType.Warning
                );
                return;
            }

            EditorGUILayout.LabelField(
                "Story",
                string.IsNullOrWhiteSpace(story.StoryTitle)
                    ? story.name
                    : story.StoryTitle
            );

            EditorGUILayout.LabelField(
                "Branches",
                generator.BranchCount.ToString()
            );

            EditorGUILayout.LabelField(
                "Viewpoints",
                generator.TotalViewpointCount.ToString()
            );
        }
    }

    private void DrawGenerationControls()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField(
            "Menu Generation",
            EditorStyles.boldLabel
        );

        bool editingMultiple = targets.Length != 1;

        using (new EditorGUI.DisabledScope(editingMultiple))
        {
            StoryRadialMenuGenerator generator =
                editingMultiple
                    ? null
                    : target as StoryRadialMenuGenerator;

            string generateLabel =
                generator != null
                    ? $"Generate {generator.TotalViewpointCount} Viewpoint Buttons"
                    : "Generate Viewpoint Buttons";

            if (GUILayout.Button(generateLabel, GUILayout.Height(32f)))
            {
                GenerateMenu(generator);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(
                    "Bind Generated Buttons",
                    GUILayout.Height(24f)))
                {
                    BindButtons(generator);
                }

                if (GUILayout.Button(
                    "Clear Generated Menu",
                    GUILayout.Height(24f)))
                {
                    ClearMenu(generator);
                }
            }
        }

        if (editingMultiple)
        {
            EditorGUILayout.HelpBox(
                "Select a single StoryRadialMenuGenerator to use generation controls.",
                MessageType.Info
            );
        }
    }

    private static void GenerateMenu(
        StoryRadialMenuGenerator generator)
    {
        if (generator == null)
        {
            return;
        }

        Undo.RecordObject(
            generator,
            "Generate Story Radial Menu"
        );

        generator.Generate();
        EditorUtility.SetDirty(generator);
    }

    private static void BindButtons(
        StoryRadialMenuGenerator generator)
    {
        if (generator == null)
        {
            return;
        }

        Undo.RecordObject(
            generator,
            "Bind Story Radial Menu"
        );

        generator.BindGeneratedButtons();
        EditorUtility.SetDirty(generator);
    }

    private static void ClearMenu(
        StoryRadialMenuGenerator generator)
    {
        if (generator == null)
        {
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Clear Generated Story Menu",
            "Remove the generated radial-menu hierarchy?",
            "Clear",
            "Cancel"
        );

        if (!confirmed)
        {
            return;
        }

        Undo.RecordObject(
            generator,
            "Clear Story Radial Menu"
        );

        generator.ClearGenerated();
        EditorUtility.SetDirty(generator);
    }
}
