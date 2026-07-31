# Multiperspective Immersive Storytelling Toolkit

A reusable Unity toolkit for authoring immersive stories that present the same topic through multiple stakeholder or thematic perspectives.

The toolkit organises a story into **branches**. Each branch represents one perspective and is associated with one Unity scene. Inside that scene, **viewpoints** define the spatial positions from which the user can observe or experience that perspective.

---

## Requirements

The toolkit has been developed and tested with:

| Component | Version |
|---|---|
| Unity Editor | **6000.4.2f1** |
| Unity generation | Unity 6 |
| UI text | TextMeshPro |
| Scene loading | Unity Scene Management |

### Recommended Unity version

Use:

```text
Unity 6000.4.2f1
```

Earlier Unity 6 versions may work but have not been validated against the current toolkit.

Older Unity releases are not officially supported.

---

## Purpose

The toolkit supports the creation of immersive narratives about contested, complex or socio-technical topics.

Instead of presenting one authoritative linear account, a story can be divided into several perspectives, for example:

- Citizens.
- Public institutions.
- Technology providers.
- Environmental organisations.
- Local communities.
- Domain experts.
- Policy makers.

Each perspective is represented as a branch with its own scene and spatial viewpoints.

---

## Core Concept

```text
Story
│
├── Branch: Perspective A
│   ├── Unity Scene
│   └── Viewpoints
│       ├── Viewpoint A1
│       ├── Viewpoint A2
│       └── Viewpoint A3
│
├── Branch: Perspective B
│   ├── Unity Scene
│   └── Viewpoints
│       ├── Viewpoint B1
│       └── Viewpoint B2
│
└── Branch: Perspective C
    ├── Unity Scene
    └── Viewpoints
        ├── Viewpoint C1
        ├── Viewpoint C2
        └── Viewpoint C3
```

The main navigation unit is:

```text
Branch + Viewpoint
```

It is not:

```text
Button = Unity Scene
```

Instead:

```text
Button = Viewpoint inside a Branch scene
```

---

## Narrative Model

### Story

A `Story` represents the complete immersive narrative.

It includes:

- A stable story identifier.
- A title.
- A description.
- A collection of branches.

Example:

```text
Story ID: urban-surveillance
Story Title: Urban Surveillance
Description: A multiperspective story about the deployment and social
             implications of surveillance technologies in public space.
```

### Branch

A `Branch` represents one perspective on the story topic.

A branch may correspond to:

- A stakeholder.
- An institution.
- A community.
- A thematic dimension.
- A political position.
- A technical interpretation.
- An economic interest.
- A social or environmental concern.

Each branch is associated with exactly one Unity scene.

Example:

```text
Branch: Citizens
Scene: Citizens.unity
```

Another branch in the same story may use a different scene:

```text
Branch: Local Government
Scene: LocalGovernment.unity
```

### Viewpoint

A `Viewpoint` represents a spatial observation position inside a branch scene.

A viewpoint does not represent another Unity scene.

It identifies where the camera, XR Origin or user rig should be placed inside the currently loaded branch scene.

A viewpoint can represent:

- A physical location.
- A stakeholder's working environment.
- A location from which an event is observed.
- A narrative moment expressed spatially.
- A different framing of the same environment.
- A point from which specific content becomes visible or audible.

Example:

```text
Branch: Citizens
Scene: Citizens.unity

Viewpoints:
├── Street
├── Home
└── Public Protest
```

All three viewpoints belong to `Citizens.unity`.

---

## Separation of Responsibilities

The toolkit separates narrative metadata from spatial scene authoring.

```text
StoryDefinition
    Defines narrative structure and references.

Unity Branch Scene
    Contains the environment and spatial viewpoints.

StoryNavigationManager
    Loads scenes and activates viewpoints.

Story Radial Menu
    Presents branches and viewpoints to the user.
```

This separation avoids storing scene-specific coordinates inside a reusable data asset.

---

## StoryDefinition

`StoryDefinition` is a `ScriptableObject` that stores the global narrative structure.

It should contain:

```text
StoryDefinition
├── Story ID
├── Story Title
├── Description
└── Branches
    ├── Branch ID
    ├── Branch Title
    ├── Description
    ├── Unity Scene reference
    └── Viewpoint metadata
        ├── Viewpoint ID
        ├── Display Title
        └── Description
```

The `StoryDefinition` should not store scene-space transforms.

It should not store:

```text
Viewpoint position
Viewpoint rotation
Camera Transform reference
XR Origin Transform reference
Scene GameObject reference
```

---

## StoryBranch

A branch definition should contain information similar to:

```text
Branch ID
Branch Title
Description
Scene Asset
Scene Path
Viewpoint Definitions
```

Conceptual structure:

```csharp
[System.Serializable]
public class StoryBranch
{
    public string branchId;
    public string branchTitle;

    [TextArea]
    public string description;

#if UNITY_EDITOR
    public UnityEditor.SceneAsset sceneAsset;
#endif

    [SerializeField]
    private string scenePath;

    public List<StoryViewpointDefinition> viewpoints;
}
```

---

## StoryViewpointDefinition

A viewpoint definition contains narrative metadata used by the menu and navigation system.

Conceptual structure:

```csharp
[System.Serializable]
public class StoryViewpointDefinition
{
    public string viewpointId;
    public string displayTitle;

    [TextArea]
    public string description;
}
```

It deliberately does not contain:

```csharp
Vector3 position;
Quaternion rotation;
Transform target;
```

The spatial configuration is managed inside the branch scene.

---

## StoryViewpoint Scene Component

Each branch scene contains one or more GameObjects with a `StoryViewpoint` component.

Example hierarchy:

```text
Citizens.unity
│
├── Environment
├── StoryContent
├── Lighting
└── Viewpoints
    ├── VP_Street
    │   └── StoryViewpoint
    │       └── Viewpoint ID: street
    │
    ├── VP_Home
    │   └── StoryViewpoint
    │       └── Viewpoint ID: home
    │
    └── VP_Protest
        └── StoryViewpoint
            └── Viewpoint ID: protest
```

The GameObject's `Transform` defines:

- World position.
- World rotation.
- Optional scale, although viewpoint scale should normally remain `(1, 1, 1)`.

Conceptual component:

```csharp
using UnityEngine;

public sealed class StoryViewpoint : MonoBehaviour
{
    [SerializeField]
    private string viewpointId;

    public string ViewpointId => viewpointId;
    public Transform TargetTransform => transform;
}
```

---

## Matching Viewpoints

The viewpoint identifier in the `StoryDefinition` must match the identifier of a `StoryViewpoint` inside the corresponding branch scene.

Example metadata:

```text
StoryDefinition
└── Branch: citizens
    └── Viewpoint ID: street
```

Matching scene object:

```text
Citizens.unity
└── VP_Street
    └── StoryViewpoint
        └── Viewpoint ID: street
```

Identifiers should be:

- Unique within their branch.
- Stable after publication.
- Written without spaces when possible.
- Lowercase and hyphenated or lowercase and underscored.

---

## Scene Organisation

Each branch should have its own Unity scene.

Recommended structure:

```text
Assets
└── Multi-perspective_toolkit
    ├── Scenes
    │   ├── Bootstrap.unity
    │   └── Stories
    │       └── UrbanSurveillance
    │           ├── Citizens.unity
    │           ├── LocalGovernment.unity
    │           └── TechnologyProvider.unity
    │
    ├── StoryDefinitions
    │   └── UrbanSurveillanceStory.asset
    │
    ├── Prefabs
    │   └── StoryViewpointButton.prefab
    │
    ├── Scripts
    │   ├── Story
    │   ├── Navigation
    │   ├── Menu
    │   └── Viewpoints
    │
    └── Editor
```

---

## Recommended Branch Scene Hierarchy

```text
BranchScene
├── Environment
├── StoryContent
├── Lighting
├── Audio
├── Viewpoints
│   ├── VP_01
│   ├── VP_02
│   └── VP_03
└── SceneMetadata
```

When using a persistent XR system, the branch scene should generally not contain another:

```text
XR Origin
Main Camera
EventSystem
Persistent Story Menu
```

---

## Navigation Model

Each button identifies:

```text
Branch ID
Viewpoint ID
```

The runtime navigation flow is:

```text
User selects a viewpoint button
              │
              ▼
Navigation Manager receives:
- Branch ID
- Viewpoint ID
              │
              ▼
Is the requested branch already active?
              │
       ┌──────┴──────┐
       │             │
      Yes            No
       │             │
       │             ▼
       │      Load branch scene
       │             │
       └──────┬──────┘
              │
              ▼
Find StoryViewpoint by ID
              │
              ▼
Move XR Origin or camera rig
              │
              ▼
Activate the requested perspective
```

---

## StoryNavigationManager

A central `StoryNavigationManager` should coordinate all runtime navigation.

Its responsibilities include:

- Tracking the active story.
- Tracking the active branch.
- Tracking the active viewpoint.
- Loading branch scenes.
- Avoiding unnecessary scene reloads.
- Waiting for asynchronous scene loading.
- Finding viewpoints by ID.
- Moving the camera or XR Origin.
- Reporting missing branches or viewpoints.
- Preventing simultaneous conflicting navigation requests.

---

## Moving the Camera or XR Origin

For a conventional non-XR application, the system may move the active camera.

For XR, moving only the headset camera is usually incorrect because headset tracking continuously updates the camera's local transform.

The recommended XR behaviour is to move the complete XR Origin or tracking-space root.

```text
XR Origin
├── Camera Offset
│   └── Main Camera
├── Left Controller
└── Right Controller
```

---

## Radial Menu Model

The radial menu represents the story structure spatially.

```text
One radial direction = One Branch
One item on that direction = One Viewpoint
```

The menu can continue using the existing radial layout logic:

```text
angle = startAngle + branchIndex × angularStep

distance = initialRadius + viewpointIndex × depthSpacing
```

This layout is visual only. It does not define the viewpoint's position inside the branch scene.

---

## Button Behaviour

Each generated button should be bound to:

```text
StoryBranch
StoryViewpointDefinition
```

A button should display the viewpoint title.

Old model:

```text
Button
└── Load its own scene
```

New model:

```text
Button
└── Request navigation to:
    ├── Branch scene
    └── Viewpoint ID
```

---

## Persistent Menu Across Scenes

Recommended hierarchy:

```text
PersistentStorySystem
├── StoryNavigationManager
├── PersistentStoryUI
│   ├── Canvas
│   │   └── RadialMenu
│   └── EventSystem
└── XR Origin
```

The persistent root can use:

```csharp
DontDestroyOnLoad(gameObject);
```

Only one instance should exist during the application.

---

## Bootstrap Scene

A dedicated bootstrap scene is recommended.

```text
Bootstrap.unity
├── PersistentStorySystem
│   ├── StoryNavigationManager
│   ├── XR Origin
│   ├── PersistentStoryUI
│   └── EventSystem
└── Initialisation
```

The bootstrap scene should:

1. Create the persistent systems.
2. Load the selected `StoryDefinition`.
3. Generate or bind the radial menu.
4. Load the initial branch.
5. Move the user to the initial viewpoint.

---

## Creating a Story Definition

In the Project window:

```text
Right-click
> Create
> Immersive Storytelling
> Story Definition
```

Recommended location:

```text
Assets/Multi-perspective_toolkit/StoryDefinitions
```

---

## Creating Branches

Add one branch for every perspective.

Each branch should define:

```text
Branch ID
Branch Title
Description
Unity Scene
Viewpoint Definitions
```

---

## Creating Viewpoint Metadata

Inside each branch, add metadata for its viewpoints.

Do not enter world coordinates in the `StoryDefinition`.

---

## Creating Viewpoints in a Branch Scene

Open the branch scene and create:

```text
Viewpoints
├── VP_Street
├── VP_Home
└── VP_Protest
```

For each viewpoint:

1. Add the `StoryViewpoint` component.
2. Enter the matching viewpoint ID.
3. Position the object in the scene.
4. Rotate it toward the intended observation direction.
5. Keep its scale at `(1, 1, 1)`.

---

## Validation

The toolkit should validate:

- Every branch has a unique ID.
- Every branch references a valid Unity scene.
- Every viewpoint definition has a unique ID within its branch.
- Every viewpoint definition has a matching `StoryViewpoint` in the branch scene.
- Every scene contains no duplicated viewpoint IDs.
- Every required scene is included in the active Build Profile.
- The navigation manager can find an XR Origin or camera rig.
- Only one persistent story system exists.

---

## Build Profile

All branch scenes must be included in the active Unity Build Profile.

```text
File
> Build Profiles
```

Add the bootstrap scene and every branch scene.

---

## Suggested Script Architecture

```text
StoryDefinition.cs
StoryBranch.cs
StoryViewpointDefinition.cs
StoryViewpoint.cs
StoryNavigationManager.cs
StoryViewpointButton.cs
StoryRadialMenuGenerator.cs
PersistentStorySystem.cs
```

Editor tools may include:

```text
StoryDefinitionEditor.cs
StoryRadialMenuGeneratorEditor.cs
StoryViewpointEditor.cs
StoryValidationWindow.cs
```

---

## Runtime Workflow

```text
Application starts
        │
        ▼
Bootstrap scene initialises persistent systems
        │
        ▼
StoryDefinition is loaded
        │
        ▼
Radial menu is generated or rebound
        │
        ▼
Initial branch scene is loaded
        │
        ▼
Initial viewpoint is located
        │
        ▼
XR Origin or camera is moved
        │
        ▼
User selects another menu item
        │
        ├── Same branch:
        │       Move to another viewpoint
        │
        └── Different branch:
                Load branch scene
                Then move to viewpoint
```

---

## Architecture Migration

The implementation is migrating from:

```text
Story
└── Branch
    └── StoryScene
        └── One Unity scene per item
```

to:

```text
Story
└── Branch
    ├── One Unity scene
    └── Viewpoints
        └── Spatial positions inside that scene
```

---

## Current Limitations

- The code migration from `StoryScene` to `StoryViewpointDefinition` is not yet complete.
- One branch maps to one Unity scene.
- Viewpoints are placed manually inside scenes.
- Viewpoint IDs must be coordinated manually between assets and scenes.
- No transition effects are defined.
- No loading screen is included.
- No built-in visited or completed state is defined.
- No Addressables integration is defined.
- XR teleportation behaviour may require adaptation to the active XR framework.

---

## Planned Features

- Automatic branch-scene creation.
- Branch-scene templates.
- Viewpoint placement tools.
- Align viewpoint to Scene view.
- Scene gizmos for viewpoint direction.
- Automatic viewpoint validation.
- Per-branch colours and icons.
- Viewpoint thumbnails.
- Visited-state indicators.
- Narrative progress tracking.
- Save and restore.
- Loading screens.
- Fade transitions.
- Additive scene loading.
- Addressables support.
- Story graph visualisation.
- Back navigation and history.
- Analytics.
- Alternative menu layouts.
- Gaze, controller, hand and tangible interaction.

---

## Recommended Authoring Workflow

```text
1. Create a StoryDefinition.
2. Define the story metadata.
3. Add one Branch per perspective or stakeholder.
4. Create one Unity scene for each Branch.
5. Assign each scene to its Branch.
6. Add viewpoint metadata to each Branch.
7. Open each Branch scene.
8. Create matching StoryViewpoint GameObjects.
9. Position and rotate the viewpoints visually.
10. Add all scenes to the active Build Profile.
11. Configure the persistent story system.
12. Generate or update the radial menu.
13. Test navigation within the same Branch.
14. Test navigation between Branches.
15. Test XR Origin or camera placement.
16. Create and test a standalone build.
```

---

## Terminology

| Term | Meaning |
|---|---|
| Story | Complete multiperspective narrative |
| Branch | One stakeholder or thematic perspective |
| Branch Scene | The Unity scene assigned to a branch |
| Viewpoint | A spatial observation position inside a branch scene |
| Viewpoint Definition | Narrative metadata stored in `StoryDefinition` |
| StoryViewpoint | Scene component defining the actual spatial transform |
| Navigation Manager | Runtime component that loads scenes and activates viewpoints |
| Radial Menu | UI representation of branches and viewpoints |

Avoid using `StoryScene` for items that actually represent viewpoints.

---

## Design Principle

> Narrative structure belongs in the `StoryDefinition`; spatial composition belongs in the Unity scene.

This separation allows authors to restructure the narrative without embedding scene transforms in data assets, while scene designers can reposition viewpoints without rewriting the global story definition.

---

## License

Add the selected project license here.

---

## Citation

If this toolkit is released as part of a research project, add the corresponding publication or project citation here.
