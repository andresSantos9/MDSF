using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom Inspector for RadialMenuGenerator.
///
/// It exposes the generation parameters and provides buttons for creating
/// and deleting the generated radial menu hierarchy.
/// </summary>
[CustomEditor(typeof(RadialMenuGenerator))]
public sealed class RadialMenuGeneratorEditor : Editor
{
    private SerializedProperty contentRootProperty;
    private SerializedProperty itemPrefabProperty;

    private SerializedProperty branchCountProperty;
    private SerializedProperty itemsPerBranchProperty;

    private SerializedProperty initialRadiusProperty;
    private SerializedProperty depthSpacingProperty;
    private SerializedProperty startAngleDegreesProperty;
    private SerializedProperty clockwiseProperty;
    private SerializedProperty rotateItemsProperty;

    /// <summary>
    /// Retrieves all serialized fields when the Inspector is enabled.
    /// </summary>
    private void OnEnable()
    {
        contentRootProperty =
            serializedObject.FindProperty("contentRoot");

        itemPrefabProperty =
            serializedObject.FindProperty("itemPrefab");

        branchCountProperty =
            serializedObject.FindProperty("branchCount");

        itemsPerBranchProperty =
            serializedObject.FindProperty("itemsPerBranch");

        initialRadiusProperty =
            serializedObject.FindProperty("initialRadius");

        depthSpacingProperty =
            serializedObject.FindProperty("depthSpacing");

        startAngleDegreesProperty =
            serializedObject.FindProperty("startAngleDegrees");

        clockwiseProperty =
            serializedObject.FindProperty("clockwise");

        rotateItemsProperty =
            serializedObject.FindProperty(
                "rotateItemsWithBranch"
            );
    }

    /// <summary>
    /// Draws the custom Inspector interface.
    /// </summary>
    public override void OnInspectorGUI()
    {
        /*
         * Synchronize the SerializedObject with the current state
         * of the inspected component.
         */
        serializedObject.Update();

        DrawReferencesSection();

        EditorGUILayout.Space(8f);

        DrawGenerationSection();

        EditorGUILayout.Space(8f);

        DrawLayoutSection();

        EditorGUILayout.Space(12f);

        /*
         * Apply the values entered in the Inspector before running
         * any generation operation.
         */
        serializedObject.ApplyModifiedProperties();

        DrawGenerationButtons();
    }

    /// <summary>
    /// Draws references to the layout container and item prefab.
    /// </summary>
    private void DrawReferencesSection()
    {
        EditorGUILayout.LabelField(
            "References",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            contentRootProperty,
            new GUIContent(
                "Content Root",
                "Container used as the center of the radial menu."
            )
        );

        EditorGUILayout.PropertyField(
            itemPrefabProperty,
            new GUIContent(
                "Item Prefab",
                "Prefab instantiated for each generated item."
            )
        );
    }

    /// <summary>
    /// Draws the fields that determine the number of generated elements.
    /// </summary>
    private void DrawGenerationSection()
    {
        EditorGUILayout.LabelField(
            "Generation",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            branchCountProperty,
            new GUIContent(
                "Branches",
                "Number of radial directions."
            )
        );

        EditorGUILayout.PropertyField(
            itemsPerBranchProperty,
            new GUIContent(
                "Items per Branch",
                "Number of depth levels generated in every branch."
            )
        );

        /*
         * Ensure that both values remain valid even when the user types
         * zero or a negative number directly into the Inspector.
         */
        branchCountProperty.intValue =
            Mathf.Max(
                1,
                branchCountProperty.intValue
            );

        itemsPerBranchProperty.intValue =
            Mathf.Max(
                1,
                itemsPerBranchProperty.intValue
            );

        int totalItems =
            branchCountProperty.intValue *
            itemsPerBranchProperty.intValue;

        EditorGUILayout.HelpBox(
            $"{totalItems} elements will be generated: " +
            $"{branchCountProperty.intValue} branches × " +
            $"{itemsPerBranchProperty.intValue} items.",
            MessageType.Info
        );
    }

    /// <summary>
    /// Draws the parameters that control the radial distribution.
    /// </summary>
    private void DrawLayoutSection()
    {
        EditorGUILayout.LabelField(
            "Radial Layout",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            initialRadiusProperty,
            new GUIContent(
                "Initial Radius",
                "Distance from the center to the first item."
            )
        );

        EditorGUILayout.PropertyField(
            depthSpacingProperty,
            new GUIContent(
                "Depth Spacing",
                "Distance between consecutive items in a branch."
            )
        );

        EditorGUILayout.PropertyField(
            startAngleDegreesProperty,
            new GUIContent(
                "Start Angle",
                "Angle of the first branch. 90 degrees points upwards."
            )
        );

        EditorGUILayout.PropertyField(
            clockwiseProperty,
            new GUIContent(
                "Clockwise",
                "Generate branches in clockwise order."
            )
        );

        EditorGUILayout.PropertyField(
            rotateItemsProperty,
            new GUIContent(
                "Rotate Items",
                "Rotate each item according to its branch direction."
            )
        );

        /*
         * Negative distances are not valid for this layout.
         */
        initialRadiusProperty.floatValue =
            Mathf.Max(
                0f,
                initialRadiusProperty.floatValue
            );

        depthSpacingProperty.floatValue =
            Mathf.Max(
                0f,
                depthSpacingProperty.floatValue
            );
    }

    /// <summary>
    /// Draws the buttons used to generate or remove the radial menu.
    /// </summary>
    private void DrawGenerationButtons()
    {
        RadialMenuGenerator generator =
            (RadialMenuGenerator)target;

        bool hasPrefab =
            itemPrefabProperty.objectReferenceValue != null;

        if (!hasPrefab)
        {
            EditorGUILayout.HelpBox(
                "Assign an Item Prefab before generating the menu.",
                MessageType.Warning
            );
        }

        /*
         * The Generate button remains disabled until an item prefab
         * has been assigned.
         */
        using (new EditorGUI.DisabledScope(!hasPrefab))
        {
            if (GUILayout.Button(
                $"Generate {generator.TotalItemCount} Items",
                GUILayout.Height(34f)
            ))
            {
                generator.Generate();
            }
        }

        if (GUILayout.Button(
            "Clear Generated Items",
            GUILayout.Height(24f)
        ))
        {
            generator.ClearGenerated();
        }
    }
}