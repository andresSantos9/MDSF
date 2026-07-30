# Unity Radial Menu Generator

A Unity editor tool that generates UI elements in a radial layout.

The menu is divided into a configurable number of **branches**. Each branch contains a configurable number of **items**, positioned at increasing distances from the center.

## Features

- Configure the number of radial branches.
- Configure the number of items per branch.
- Set the initial radius and spacing between depth levels.
- Generate the menu directly from the Unity Inspector.
- Clear and regenerate the hierarchy.
- Preserve prefab connections in Edit Mode.
- Support Unity's Undo system.
- Optionally rotate items according to their branch direction.

## Requirements

- Unity with the uGUI system available.
- A UI prefab whose root object contains a `RectTransform`.
- A `Canvas` in the scene.

## Project Structure

Place the scripts in the following locations:

```text
Assets
├── Scripts
│   └── RadialMenuGenerator.cs
└── Editor
    └── RadialMenuGeneratorEditor.cs
```

`RadialMenuGeneratorEditor.cs` must be placed inside a folder named `Editor`. Unity excludes editor-only scripts from runtime builds.

## Installation

1. Create the following folders if they do not already exist:

   ```text
   Assets/Scripts
   Assets/Editor
   Assets/Prefabs
   ```

2. Place `RadialMenuGenerator.cs` in:

   ```text
   Assets/Scripts/RadialMenuGenerator.cs
   ```

3. Place `RadialMenuGeneratorEditor.cs` in:

   ```text
   Assets/Editor/RadialMenuGeneratorEditor.cs
   ```

4. Return to Unity and wait for script compilation to finish.

5. Open the Console:

   ```text
   Window > General > Console
   ```

6. Resolve any compilation errors before continuing.

## Scene Setup

### 1. Create a Canvas

In the Hierarchy:

```text
Right-click
> UI
> Canvas
```

Unity normally creates an `EventSystem` automatically when the first UI element is added.

The initial hierarchy should resemble:

```text
Canvas
EventSystem
```

### 2. Create the radial menu container

Create an empty child under the Canvas:

```text
Right-click Canvas
> Create Empty
```

Rename it:

```text
RadialMenu
```

The object must use a `RectTransform`.

Configure its `RectTransform` so that the menu origin is located at the center:

```text
Anchor Min:  X 0.5, Y 0.5
Anchor Max:  X 0.5, Y 0.5
Pivot:       X 0.5, Y 0.5
Position:    X 0, Y 0
```

The hierarchy should now resemble:

```text
Canvas
└── RadialMenu
```

### 3. Add the generator component

Select `RadialMenu` and add:

```text
Add Component
> Radial Menu Generator
```

The custom Inspector should display the following sections:

```text
References
Generation
Radial Layout
Generate Items
Clear Generated Items
```

If these sections do not appear, see the [Troubleshooting](#troubleshooting) section.

## Creating the Item Prefab

### 1. Create a UI element

Inside the Canvas, create a button:

```text
Right-click Canvas
> UI
> Button - TextMeshPro
```

A standard uGUI button can also be used.

Rename it:

```text
RadialMenuItem
```

Configure its dimensions and visual appearance. For example:

```text
Width:  120
Height: 50
```

The root object of the prefab must contain a `RectTransform`.

### 2. Create the prefab asset

Drag `RadialMenuItem` from the Hierarchy into:

```text
Assets/Prefabs
```

This creates:

```text
Assets/Prefabs/RadialMenuItem.prefab
```

After creating the prefab, delete the original `RadialMenuItem` instance from the scene. The generator will create the required instances.

## Configuring the Generator

Select the `RadialMenu` object.

### References

Assign the prefab:

```text
Item Prefab: RadialMenuItem.prefab
```

The `Content Root` field is optional.

When it is empty, the generator uses the `RectTransform` of the object containing the `RadialMenuGenerator` component.

You may also explicitly assign:

```text
Content Root: RadialMenu
```

### Initial test configuration

Use the following values for the first test:

```text
Branches:          4
Items per Branch:  3

Initial Radius:    100
Depth Spacing:     80
Start Angle:       90
Clockwise:         Enabled
Rotate Items:      Disabled
```

This configuration generates:

```text
4 branches × 3 items = 12 items
```

With a start angle of 90 degrees, the first branch points upward.

The four branches are distributed approximately as follows:

```text
Branch 0: Up
Branch 1: Right
Branch 2: Down
Branch 3: Left
```

## Generating the Menu

Press the button displayed in the Inspector:

```text
Generate 12 Items
```

The generated elements should appear immediately in both the Scene view and the Game view.

The resulting hierarchy should resemble:

```text
Canvas
└── RadialMenu
    └── __GeneratedRadialMenu
        ├── Branch_00
        │   ├── Item_B00_D00
        │   ├── Item_B00_D01
        │   └── Item_B00_D02
        ├── Branch_01
        │   ├── Item_B01_D00
        │   ├── Item_B01_D01
        │   └── Item_B01_D02
        ├── Branch_02
        │   ├── Item_B02_D00
        │   ├── Item_B02_D01
        │   └── Item_B02_D02
        └── Branch_03
            ├── Item_B03_D00
            ├── Item_B03_D01
            └── Item_B03_D02
```

## Layout Parameters

### Branches

Defines the number of radial directions.

```text
Branches: 4
```

creates four equally spaced directions.

### Items per Branch

Defines the number of depth levels in every branch.

```text
Items per Branch: 3
```

creates three elements along each radial direction.

All branches currently receive the same number of items.

### Initial Radius

Defines the distance from the center to the first item in each branch.

```text
Initial Radius: 100
```

### Depth Spacing

Defines the additional distance between consecutive items in the same branch.

```text
Depth Spacing: 80
```

The distance of an item is calculated as:

```text
distance = initialRadius + itemIndex × depthSpacing
```

### Start Angle

Defines the orientation of the first branch.

Common values are:

```text
0     Right
90    Up
180   Left
270   Down
```

### Clockwise

When enabled, branch angles increase in the clockwise direction.

When disabled, branches are distributed counterclockwise.

### Rotate Items

When disabled, all generated elements remain upright.

When enabled, each element rotates according to the direction of its branch.

For buttons containing text, keeping this option disabled is usually preferable.

## Regenerating the Menu

Change any generation or layout parameter and press `Generate` again.

For example:

```text
Branches:          6
Items per Branch:  4
Initial Radius:    120
Depth Spacing:     70
```

The generator removes the previous `__GeneratedRadialMenu` hierarchy before creating the new one.

It does not accumulate duplicate generations.

## Clearing the Menu

Press:

```text
Clear Generated Items
```

This removes the generated hierarchy without removing the generator component or its configuration.

## Undo Support

Generation and deletion operations are registered with Unity's Undo system in Edit Mode.

Use:

```text
Ctrl+Z
```

or, on macOS:

```text
Command+Z
```

to restore the previous state.

## Testing Button Interaction

Enter Play Mode and click the generated buttons.

The scene should contain:

```text
Canvas
├── Graphic Raycaster
└── EventSystem
```

The Canvas normally includes a `GraphicRaycaster`, and Unity normally creates an `EventSystem` when UI elements are added.

The current generator only creates and positions the elements. It does not assign a unique action to every generated button.

Actions already configured in the prefab are inherited by every generated instance.

To support different actions for each branch and depth level, add a metadata component containing values such as:

```csharp
public int BranchIndex;
public int DepthIndex;
```

The generator can then assign these values when each item is created.

## Expected Layout

With four branches and three items per branch, the layout resembles:

```text
                    [B0-D2]
                    [B0-D1]
                    [B0-D0]

[B3-D2] [B3-D1] [B3-D0]   CENTER   [B1-D0] [B1-D1] [B1-D2]

                    [B2-D0]
                    [B2-D1]
                    [B2-D2]
```

Where:

- `B` is the branch index.
- `D` is the depth or item index.
- Indexes start at zero.

## Troubleshooting

### The custom Inspector does not appear

Check the following:

- `RadialMenuGeneratorEditor.cs` is inside a folder named `Editor`.
- The file is not inside a runtime-only assembly definition.
- The class name is exactly `RadialMenuGeneratorEditor`.
- The generator class is exactly `RadialMenuGenerator`.
- The Unity Console contains no compilation errors.
- The editor script contains the `CustomEditor` attribute.

Expected attribute:

```csharp
[CustomEditor(typeof(RadialMenuGenerator))]
```

### The Generate button is disabled

Assign a prefab to:

```text
Item Prefab
```

The editor intentionally disables generation when no prefab is assigned.

### The generated elements are not visible

Check the following:

- The generator object is inside a Canvas.
- The prefab root has a `RectTransform`.
- The prefab scale is `(1, 1, 1)`.
- The prefab contains a visible UI `Graphic`, such as an `Image` or TextMeshPro element.
- `Initial Radius` and `Depth Spacing` are appropriate for the Canvas size.
- The generated items are not outside the visible Canvas area.
- The Canvas render mode and camera configuration are correct.

Try these initial values:

```text
Initial Radius: 100
Depth Spacing:  80
```

### Elements appear in an unexpected direction

Check:

```text
Start Angle
Clockwise
```

Use:

```text
Start Angle: 90
```

to make the first branch point upward.

### The elements overlap

Increase:

```text
Initial Radius
Depth Spacing
```

Also verify that the prefab dimensions are not larger than the spacing between items.

### Text appears rotated

Disable:

```text
Rotate Items
```

### Ctrl+Z does not restore the hierarchy

Undo support is intended for generation performed in Edit Mode.

Operations performed while the application is running use runtime object creation and destruction instead.

### The prefab connection is lost

Use a prefab asset from the Project window rather than a scene object.

The generator uses Unity's prefab instantiation API in Edit Mode when the assigned object is a prefab asset.

## Current Limitations

- Every branch contains the same number of items.
- Generated items do not yet receive individual labels automatically.
- Generated buttons do not yet receive unique click callbacks.
- Branches are distributed uniformly around 360 degrees.
- The tool does not yet support partial arcs or configurable angular ranges.
- Generation is manual through the Inspector rather than automatic when parameters change.

## Relevant Unity APIs

The implementation uses the following Unity APIs:

- `UnityEngine.RectTransform`
- `UnityEngine.Object.Instantiate`
- `UnityEditor.Editor`
- `UnityEditor.CustomEditor`
- `UnityEditor.SerializedObject`
- `UnityEditor.SerializedProperty`
- `UnityEditor.PrefabUtility`
- `UnityEditor.Undo`

## Suggested Next Step

The next useful extension is to add an item metadata component so each generated element knows:

```text
Branch index
Depth index
Item identifier
Displayed label
Click action
```

This would allow every generated button to execute a different action while preserving the automatic radial layout.
