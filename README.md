# Multiperspective Story Radial Menu Toolkit

A reusable Unity toolkit for designing **multiperspective immersive data stories for contested socio-technical systems**.

The toolkit generates a radial navigation menu from a structured story definition:

- Each **branch** represents a perspective, stakeholder, interpretation, topic, or narrative path.
- Each **button** represents a Unity scene belonging to that branch.
- The order of scenes inside a branch determines their radial depth.
- Selecting a button loads the associated Unity scene.
- The complete menu can persist across scene changes.

## Requirements

The toolkit has been developed and tested with the following Unity version:

| Software | Version |
|----------|---------|
| Unity Editor | **6000.4.2f1 (Unity 6 LTS)** |

### Compatibility

- **Recommended:** Unity **6000.4.2f1**
- Earlier Unity 6 versions may work but have not been validated.
- Older Unity releases (2022 LTS, 2023 LTS, etc.) are **not officially supported**.

The toolkit relies on Unity 6 APIs and editor workflows, including:

- Build Profiles
- Unity 6 UI workflow
- `SceneManager.LoadSceneAsync`
- `ScriptableObject`-based story definitions
- Custom Editor tooling

## Features

- Story-driven radial menu generation.
- Reusable `StoryDefinition` assets.
- Different numbers of scenes per branch.
- Automatic button labels from scene titles.
- Automatic Unity scene assignment.
- Asynchronous scene loading.
- Persistent navigation across scenes.
- Edit Mode generation through a custom Inspector.
- Runtime rebinding of generated buttons.
- Prefab connection preservation in Edit Mode.
- Unity Undo support.
- Configurable radial layout:
  - Initial radius.
  - Depth spacing.
  - Start angle.
  - Clockwise or counterclockwise distribution.
  - Optional button rotation.

## Story model

```text
Story
└── Branch / Perspective
    └── Story Scene / Button
        ├── Scene ID
        ├── Display title
        ├── Description
        └── Unity Scene asset
```

Example:

```text
Story: Urban Surveillance

├── Citizens
│   ├── Daily Experience
│   ├── Privacy Concerns
│   └── Community Response
│
├── Local Government
│   ├── Policy Motivation
│   └── System Deployment
│
└── Technology Provider
    ├── System Design
    ├── Data Processing
    └── Commercial Interests
```

## Recommended project structure

```text
Assets
└── Multi-perspective_toolkit
    ├── Scripts
    │   └── Story
    │       ├── StoryDefinition.cs
    │       ├── StorySceneButton.cs
    │       ├── StoryRadialMenuGenerator.cs
    │       └── PersistentStoryMenu.cs
    │
    ├── Editor
    │   └── StoryRadialMenuGeneratorEditor.cs
    │
    ├── Prefabs
    │   └── StorySceneButton.prefab
    │
    ├── StoryDefinitions
    │   └── ExampleStory.asset
    │
    └── Scenes
        ├── Bootstrap.unity
        ├── SceneA.unity
        ├── SceneB.unity
        └── SceneC.unity
```

`StoryRadialMenuGeneratorEditor.cs` must be inside an `Editor` folder. Runtime scripts must not be placed inside an `Editor` folder.

## Components

### `StoryDefinition`

A `ScriptableObject` containing the story structure.

It stores:

```text
Story ID
Story Title
Description
Branches
    Branch ID
    Branch Title
    Branch Description
    Scenes
        Scene ID
        Display Title
        Description
        Scene Asset
```

### `StoryRadialMenuGenerator`

Reads a `StoryDefinition` and generates the radial menu.

It determines:

- The number of radial branches.
- The number of buttons in each branch.
- The radial position of every button.
- The `StoryScene` assigned to every button.

### `StorySceneButton`

Connects a generated UI button to one `StoryScene`.

It is responsible for:

- Displaying the scene title.
- Enabling or disabling the button.
- Loading the associated Unity scene.
- Preventing invalid scene-loading requests.

### `PersistentStoryMenu`

Keeps the menu alive when loading another scene by calling:

```csharp
DontDestroyOnLoad(gameObject);
```

The persistent root object and all its children remain active when scenes are loaded with `LoadSceneMode.Single`.

### `StoryRadialMenuGeneratorEditor`

Provides the custom Unity Inspector with:

- Story summary.
- Generate button.
- Bind button.
- Clear button.
- Layout configuration.
- Runtime-generation option.

## Installation

1. Copy the runtime scripts into:

   ```text
   Assets/Multi-perspective_toolkit/Scripts/Story
   ```

2. Copy the editor script into:

   ```text
   Assets/Multi-perspective_toolkit/Editor
   ```

3. Return to Unity and wait for compilation.

4. Open:

   ```text
   Window > General > Console
   ```

5. Resolve all compilation errors before continuing.

## Creating a Story Definition

In the Unity Project window:

```text
Right-click
> Create
> Immersive Storytelling
> Story Definition
```

Create the asset inside:

```text
Assets/Multi-perspective_toolkit/StoryDefinitions
```

Example:

```text
Story ID: urban-surveillance
Story Title: Urban Surveillance
Description: A multiperspective immersive story about urban surveillance.
```

## Configuring branches

Increase the `Branches` list size.

Example:

```text
Branches
├── Element 0
│   ├── Branch ID: citizens
│   ├── Branch Title: Citizens
│   └── Scenes
│
├── Element 1
│   ├── Branch ID: government
│   ├── Branch Title: Local Government
│   └── Scenes
│
└── Element 2
    ├── Branch ID: provider
    ├── Branch Title: Technology Provider
    └── Scenes
```

Each branch becomes one radial direction.

## Configuring story scenes

Inside each branch, increase the `Scenes` list size.

Example:

```text
Branch: Citizens

Scenes
├── Element 0
│   ├── Scene ID: daily-experience
│   ├── Display Title: Daily Experience
│   ├── Description: ...
│   └── Scene Asset: CitizenDailyExperience.unity
│
├── Element 1
│   ├── Scene ID: privacy-concerns
│   ├── Display Title: Privacy Concerns
│   ├── Description: ...
│   └── Scene Asset: CitizenPrivacyConcerns.unity
│
└── Element 2
    ├── Scene ID: community-response
    ├── Display Title: Community Response
    ├── Description: ...
    └── Scene Asset: CitizenCommunityResponse.unity
```

Scene order determines radial depth:

```text
Element 0 = closest to the center
Element 1 = second depth level
Element 2 = third depth level
```

Different branches can contain different numbers of scenes.

## Creating the button prefab

Create a UI button:

```text
Right-click Canvas
> UI
> Button - TextMeshPro
```

Rename it:

```text
StorySceneButton
```

The prefab root must contain:

```text
StorySceneButton
├── RectTransform
├── Image
├── Button
└── StorySceneButton component
```

The label should contain a `TextMeshProUGUI` component.

Assign the label to:

```text
StorySceneButton component
└── Title Text
```

Save the prefab in:

```text
Assets/Multi-perspective_toolkit/Prefabs
```

## Creating the radial menu

Create a Canvas and an empty UI object:

```text
Canvas
└── RadialMenu
```

Configure the `RadialMenu` RectTransform:

```text
Anchor Min: 0.5, 0.5
Anchor Max: 0.5, 0.5
Pivot:      0.5, 0.5
Position:   0, 0
```

Add:

```text
StoryRadialMenuGenerator
```

Assign:

```text
Story Definition: your StoryDefinition asset
Item Prefab: StorySceneButton.prefab
Content Root: optional
```

If `Content Root` is empty, the generator uses its own `RectTransform`.

## Radial layout parameters

Recommended initial values:

```text
Initial Radius: 100
Depth Spacing:  80
Start Angle:    90
Clockwise:      Enabled
Rotate Items:   Disabled
```

### Initial Radius

Distance between the center and the first button in each branch.

### Depth Spacing

Additional distance between consecutive scenes in the same branch.

```text
distance = initialRadius + sceneIndex * depthSpacing
```

### Start Angle

Orientation of the first branch:

```text
0 degrees   = right
90 degrees  = up
180 degrees = left
270 degrees = down
```

### Clockwise

Determines the direction in which branches are distributed.

### Rotate Items

When enabled, buttons rotate according to their branch direction. For readable text buttons, this is normally disabled.

## Generating the menu

Select the object containing `StoryRadialMenuGenerator` and press:

```text
Generate N Story Scene Buttons
```

The generated hierarchy resembles:

```text
RadialMenu
└── __GeneratedRadialMenu
    ├── Branch_00
    │   ├── Scene_00
    │   ├── Scene_01
    │   └── Scene_02
    │
    ├── Branch_01
    │   ├── Scene_00
    │   └── Scene_01
    │
    └── Branch_02
        ├── Scene_00
        ├── Scene_01
        └── Scene_02
```

The generator preserves prefab connections and registers Edit Mode generation with Unity's Undo system.

## Edit Mode and runtime generation

### Recommended: generate in Edit Mode

```text
Generate On Start: Disabled
```

Workflow:

```text
1. Configure the StoryDefinition.
2. Generate the radial menu in Edit Mode.
3. Save the Unity scene.
4. Enter Play Mode.
5. Existing buttons are rebound to their StoryScene data.
```

### Runtime generation

```text
Generate On Start: Enabled
```

Use this when the generated hierarchy is not saved in the scene. Avoid combining a pre-generated hierarchy with unnecessary runtime regeneration.

## Adding scenes to the Build Profile

Every Unity scene referenced by a `StoryScene` must be included in the active Build Profile.

Open:

```text
File > Build Profiles
```

Select the active profile and add all story scenes to:

```text
Scene List
```

Example:

```text
Bootstrap.unity
ExoOperational.unity
CitizenDailyExperience.unity
CitizenPrivacyConcerns.unity
```

If a scene is missing, Unity reports that it could not be loaded because it was not added to the active Build Profile or shared scene list.

## Persistent menu across scenes

By default, scene objects are destroyed when another scene is loaded with `LoadSceneMode.Single`.

Create a persistent root:

```text
PersistentStoryUI
├── Canvas
│   └── RadialMenu
│       ├── StoryRadialMenuGenerator
│       └── __GeneratedRadialMenu
└── EventSystem
```

Add `PersistentStoryMenu` to:

```text
PersistentStoryUI
```

The object should be at the scene root.

Correct:

```text
Scene
├── PersistentStoryUI
├── XR Origin
└── Environment
```

Avoid placing it under another scene object unless that complete parent hierarchy is also intended to persist.

## Avoiding duplicate persistent menus

Only the initial or bootstrap scene should contain `PersistentStoryUI`.

Narrative scenes should not contain another copy of:

```text
Canvas
StoryRadialMenuGenerator
PersistentStoryMenu
EventSystem
```

`PersistentStoryMenu` can reject duplicate instances, but avoiding duplicates is preferable.

## EventSystem configuration

The persistent menu requires an active `EventSystem`.

Recommended hierarchy:

```text
PersistentStoryUI
├── Canvas
└── EventSystem
    ├── EventSystem
    └── Input System UI Input Module
```

For XR projects, use the UI input module required by the active XR interaction system.

Do not keep multiple active EventSystems across loaded scenes.

## Canvas render modes

### Screen Space - Overlay

The simplest configuration. It does not require a camera reference.

### Screen Space - Camera

The Canvas references a scene camera. When a new scene is loaded, assign the new active camera to `Canvas.worldCamera`.

Every narrative scene should contain a camera tagged:

```text
MainCamera
```

### World Space

Recommended for spatial and XR interfaces.

The menu persists, but its world position also persists. It may need to be repositioned relative to the active XR camera after each scene load.

## Recommended XR architecture

### Persistent XR system

```text
PersistentXRSystem
├── XR Origin
├── Main Camera
├── Controllers
├── EventSystem
└── Story Canvas
```

Narrative scenes contain only environment and story content.

### XR system per scene

Persist only the story menu and reconnect or reposition it after every scene load.

This requires more scene-specific configuration.

## Scene loading behaviour

Each button loads its assigned scene using:

```csharp
SceneManager.LoadSceneAsync(
    storyScene.ScenePath,
    LoadSceneMode.Single
);
```

The persistent menu survives because its root is marked with:

```csharp
DontDestroyOnLoad(gameObject);
```

## Updating the story

Regenerate the menu when any of the following changes:

```text
Branch added
Branch removed
Scene added
Scene removed
Scene order changed
```

Use:

```text
Generate Story Scene Buttons
```

When only runtime references need to be restored, use:

```text
Bind Generated Story Buttons
```

To remove the generated hierarchy, use:

```text
Clear Generated Story Menu
```

## Troubleshooting

### Story Definition does not appear in the Create menu

Check:

- `StoryDefinition.cs` is outside every `Editor` folder.
- The class inherits from `ScriptableObject`.
- The class has a `CreateAssetMenu` attribute.
- Unity has no compilation errors.
- The Create menu is opened in the Project window.

Expected path:

```text
Create
> Immersive Storytelling
> Story Definition
```

### Generate button is disabled

Check:

- A `StoryDefinition` is assigned.
- The story contains at least one branch.
- The story contains at least one scene.
- An item prefab is assigned.
- The prefab root has a `RectTransform`.
- The prefab root has a `StorySceneButton`.

### Buttons are not visible

Check:

- The menu is inside a Canvas.
- The prefab contains visible UI graphics.
- Radius and spacing values fit the Canvas.
- The menu object uses a centered `RectTransform`.
- The Canvas render mode is configured correctly.

### Scene cannot be loaded

Add the scene to:

```text
File
> Build Profiles
> Active Profile
> Scene List
```

Also confirm that the scene path stored in `StoryDefinition` is valid.

### Menu disappears after loading a scene

Check:

- `PersistentStoryMenu` is attached to the persistent root.
- The persistent object is a root GameObject.
- The Canvas and radial menu are children of that root.
- Loaded scenes do not contain duplicate menu instances.

### Buttons stop responding after loading a scene

Check:

- The persistent hierarchy contains an `EventSystem`.
- Narrative scenes do not introduce conflicting EventSystems.
- The correct UI input module is active.
- Camera-dependent Canvases reference the new active camera.

### Duplicate menu appears

Only the bootstrap scene should contain the persistent menu. Remove menu instances from narrative scenes.

### Inspector errors when entering Play Mode

Some Unity 6 versions can report editor-only exceptions such as:

```text
MissingReferenceException in GameObjectInspector
SerializedObjectNotCreatableException in RectTransformEditor
```

These errors can be caused by a locked Inspector retaining a reference to a scene object during Play Mode transitions.

Possible mitigations:

- Unlock all Inspector windows.
- Close additional Inspector tabs.
- Avoid selecting generated buttons before entering Play Mode.
- Reset the Unity layout.
- Restart Unity.
- Update to a newer stable Unity patch.

These errors normally do not affect runtime behaviour or final builds.

### Menu works in Play Mode but not in a build

Check:

- All story scenes are included in the active Build Profile.
- Runtime scripts are outside `Editor` folders.
- Runtime classes do not directly depend on `UnityEditor`.
- The correct input system is enabled.
- The bootstrap scene is included and loaded first.

## Current limitations

- Branches are distributed uniformly across 360 degrees.
- Partial arcs are not yet supported.
- Button actions currently load Unity scenes.
- Scene transitions do not yet include a loading screen.
- World-space XR menus may require recentering after scene changes.
- Per-branch visual styling is not generated automatically.
- Progress, visited state and completion state are not yet implemented.

## Suggested future extensions

- Per-branch colours and icons.
- Scene thumbnails.
- Visited and completed scene states.
- Story progress persistence.
- Locked and unlocked scenes.
- Scene-transition animations.
- Loading screens.
- Partial radial arcs.
- Branch labels.
- Addressables support.
- Additive scene loading.
- Scene-history and back navigation.
- XR recentering and gaze-based activation.
- Narrative relationship visualisation between branches.

## Relevant Unity APIs

- `UnityEngine.ScriptableObject`
- `UnityEngine.CreateAssetMenuAttribute`
- `UnityEngine.RectTransform`
- `UnityEngine.UI.Button`
- `UnityEngine.Object.Instantiate`
- `UnityEngine.Object.DontDestroyOnLoad`
- `UnityEngine.SceneManagement.SceneManager`
- `UnityEngine.SceneManagement.SceneManager.LoadSceneAsync`
- `UnityEngine.SceneManagement.LoadSceneMode`
- `UnityEngine.EventSystems.EventSystem`
- `UnityEditor.Editor`
- `UnityEditor.CustomEditor`
- `UnityEditor.PrefabUtility`
- `UnityEditor.Undo`
- `UnityEditor.SceneAsset`
- `UnityEditor.AssetDatabase`

## Recommended workflow

```text
1. Create or update a StoryDefinition.
2. Assign a Unity scene to every StoryScene.
3. Add all scenes to the active Build Profile.
4. Configure the StorySceneButton prefab.
5. Assign the story and prefab to StoryRadialMenuGenerator.
6. Generate the radial hierarchy in Edit Mode.
7. Place the menu under PersistentStoryUI.
8. Add PersistentStoryMenu to the root.
9. Keep one persistent EventSystem.
10. Save the bootstrap scene.
11. Enter Play Mode and test scene navigation.
12. Build and verify the application outside the Unity Editor.
```

