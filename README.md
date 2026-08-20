# Multiperspective Immersive Storytelling Toolkit

A reusable Unity toolkit for authoring immersive stories that present the same topic through multiple stakeholder or thematic perspectives.

The toolkit organises a story around a single **Shared Origin** and several **branches**. The Shared Origin represents the common, least-focalised narrative position and has its own Unity scene. Each branch represents one perspective and is associated with one Unity scene. Inside that scene, **viewpoints** define the spatial positions from which the user can observe or experience that perspective.

---

## Current Implementation

The current toolkit includes:

- Story data defined with a `StoryDefinition` ScriptableObject.
- One shared-origin Unity scene per story.
- One Unity scene per story branch.
- Spatial viewpoints identified by stable IDs.
- Additive loading and unloading of the shared-origin and branch scenes.
- Camera or XR Origin movement between the Shared Origin and viewpoints.
- A generated radial navigation menu with the Shared Origin at its centre.
- One branch label at the outer end of each radial direction.
- Optional Shared Origin and viewpoint thumbnails and titles.
- Shared-origin and viewpoint-specific media playback.
- Complete media stop, reset and restart when leaving and re-entering narrative states.
- Session-only viewpoint progress tracking with `NotVisited`, `Partial` and `Completed` states.
- Radial-menu progress overlays: transparent for unvisited viewpoints, semi-transparent grey for partially viewed viewpoints and semi-transparent green for completed viewpoints.
- A persistent runtime system containing global navigation, XR and UI infrastructure.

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
├── Shared Origin
│   └── Unity Scene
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

The Shared Origin is the common least-focalised narrative state. Perspectival deepening begins from this shared position and continues outward through the viewpoints of each branch.

The main perspectival navigation unit is:

```text
Branch + Viewpoint
```

The Shared Origin is a separate narrative state and does not belong to any branch.

It is not:

```text
Button = Unity Scene
```

Instead:

```text
Central button = Shared Origin
Branch button = Viewpoint inside a Branch scene
```

---

## Narrative Model

### Story

A `Story` represents the complete immersive narrative.

It includes:

- A stable story identifier.
- A title.
- A description.
- One Shared Origin.
- A collection of branches.

Example:

```text
Story ID: urban-surveillance
Story Title: Urban Surveillance
Description: A multiperspective story about the deployment and social
             implications of surveillance technologies in public space.
```

### Shared Origin

The `Shared Origin` represents the common, least-focalised narrative position from which the different perspectives emerge.

It belongs to no individual stakeholder or branch.

Each story contains exactly one Shared Origin with:

- A title.
- A description.
- An optional thumbnail.
- A Unity scene reference.
- A runtime-safe scene path.

The Shared Origin scene contains a `StoryOriginAnchor` that defines the position and rotation used when the XR Origin or camera rig navigates back to the common narrative state.

Optional shared-origin media can be controlled with a `StoryOriginMediaController`.

The Shared Origin is represented at the geometric centre of the radial menu.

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
    Defines narrative structure, Shared Origin and branch references.

Shared Origin Scene
    Contains the common least-focalised narrative state.

Unity Branch Scene
    Contains the environment and spatial viewpoints.

StoryNavigationManager
    Loads narrative scenes and activates the Shared Origin or viewpoints.

Story Radial Menu
    Presents the Shared Origin, branches and viewpoints to the user.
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
├── Shared Origin
│   ├── Title
│   ├── Description
│   ├── Thumbnail
│   └── Unity Scene reference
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

Each branch scene contains one or more GameObjects with a `StoryViewpoint`
component.

Recommended hierarchy:

```text
Citizens.unity
│
├── Environment
├── StoryContent
├── Lighting
└── Viewpoints
    ├── StoryViewpointRegistry
    │
    ├── VP_Street
    │   ├── StoryViewpoint
    │   ├── StoryViewpointMediaController
    │   └── Media
    │       ├── Narration
    │       ├── Character
    │       ├── Timeline
    │       └── Particles
    │
    ├── VP_Home
    │   ├── StoryViewpoint
    │   ├── StoryViewpointMediaController
    │   └── Media
    │
    └── VP_Protest
        ├── StoryViewpoint
        ├── StoryViewpointMediaController
        └── Media
```

The viewpoint GameObject's `Transform` defines its world position and rotation.

`StoryViewpoint` contains:

- The stable viewpoint ID.
- An optional explicit navigation target.
- An optional reference to a `StoryViewpointMediaController`.
- The active/inactive state of the viewpoint.

When no navigation target is assigned, the viewpoint GameObject's own Transform
is used.

The `StoryViewpointMediaController` should be placed on the same GameObject as
the corresponding `StoryViewpoint`. Media components may be located on child
objects and referenced from the controller.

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

## Viewpoint Media

A viewpoint may control audio, animation, Timeline sequences, particle systems
and arbitrary GameObjects.

Place one `StoryViewpointMediaController` on the same GameObject as the
`StoryViewpoint` that owns the media:

```text
VP_Street
├── StoryViewpoint
├── StoryViewpointMediaController
└── Media
    ├── Narration
    │   └── AudioSource
    ├── Character
    │   └── Animator
    ├── Timeline
    │   └── PlayableDirector
    └── Particles
        └── ParticleSystem
```

### Media Lifecycle

The selected behaviour is complete stop and restart.

When entering a viewpoint:

1. Active objects are enabled.
2. Animators are reset and started from their configured enter state.
3. Audio starts from time zero.
4. Timelines start from time zero.
5. Particle systems are cleared and restarted.

When exiting a viewpoint:

1. Audio stops and rewinds to time zero.
2. Timelines stop and return to time zero.
3. Particles stop and are cleared.
4. Animators return to their reset or default state and are disabled.
5. Active objects are disabled.

When the user enters the viewpoint again, all assigned media starts again from
the beginning.

Disable automatic playback on controlled components:

```text
AudioSource
└── Play On Awake: Off

PlayableDirector
└── Play On Awake: Off

ParticleSystem
└── Play On Awake: Off
```

Keep `Initialize As Inactive` enabled on the media controller.

Each Animator entry can define:

```text
Animator
Enter State
Reset State
Layer
```

Do not add the viewpoint root itself to `Active Objects`, because disabling it
would also disable the `StoryViewpoint` and its media controller.

### Viewpoint Progress Completion

Viewpoint progress is tracked only for the current runtime session.

The available states are:

```text
NotVisited
Partial
Completed
```

A viewpoint becomes `Partial` after navigation to it succeeds and the viewpoint
is entered.

A viewpoint becomes `Completed` when the `AudioSource` assigned as
`Narration Audio` in `StoryViewpointMediaController` reaches the natural end of
its non-looping audio clip.

If the user leaves before the narration finishes, the viewpoint remains
`Partial`. When re-entered, its media restarts from the beginning as usual.
Once a viewpoint is `Completed`, its progress does not return to `Partial`.

The progress state is stored only in memory by `StoryNavigationManager`.
It survives additive scene changes during the experience but is discarded when
the application or Play Mode stops.

## Scene Organisation

Each branch should have its own Unity scene.

Recommended structure:

```text
Assets
└── Multi-perspective_toolkit
    ├── Scenes
    │   └── Stories
    │       └── UrbanSurveillance
    │           ├── SharedOrigin.unity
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

## Story Scene Generation

The Shared Origin scene and branch scenes can be generated from the selected story definition using the story scene generator.

The Shared Origin scene uses a dedicated hierarchy:

```text
SharedOrigin
├── Environment
├── StoryContent
├── Lighting
├── Audio
└── OriginAnchor
    └── StoryOriginAnchor
```

Branch scenes keep their existing viewpoint-oriented hierarchy.


Branch scenes can be generated from the selected story definition using:

```text
Assets
> Create
> Immersive Storytelling
> Generate Branch Scenes
```

The generator creates the recommended branch hierarchy, adds the viewpoint
registry and scene metadata, assigns the generated scene to its branch, and can
add it to the active Build Profile.

Generation is non-destructive. Existing branch scenes are not overwritten
automatically.

## Recommended Branch Scene Hierarchy

```text
BranchScene
├── Environment
├── StoryContent
├── Lighting
├── Audio
├── Viewpoints
│   ├── StoryViewpointRegistry
│   ├── VP_01
│   │   ├── StoryViewpoint
│   │   ├── StoryViewpointMediaController
│   │   └── Media
│   ├── VP_02
│   └── VP_03
└── SceneMetadata
    └── BranchSceneMetadata
```

The `StoryViewpointRegistry` belongs on the `Viewpoints` root and resolves
viewpoint IDs inside the loaded branch scene.

When using a persistent XR system, the branch scene should generally not contain
another:

```text
XR Origin
Main Camera
EventSystem
Persistent Story Menu
```

## Navigation Model

The radial menu exposes two navigation targets:

```text
Shared Origin
```

or:

```text
Branch ID
Viewpoint ID
```

The Shared Origin button calls `NavigateToOrigin()`. Viewpoint buttons request navigation using their branch and viewpoint identifiers.

The runtime navigation flow from the Shared Origin to a viewpoint is:

```text
User selects a viewpoint button
              │
              ▼
Exit and reset Shared Origin media
              │
              ▼
Validate branch and viewpoint IDs
              │
              ▼
Load the destination branch scene when required
              │
              ▼
Validate the StoryViewpointRegistry
              │
              ▼
Resolve the destination StoryViewpoint
              │
              ▼
Exit the previous viewpoint
and reset its media
              │
              ▼
Move the XR Origin or camera rig
              │
              ▼
Enter the destination viewpoint
and start its media from the beginning
              │
              ▼
Unload the previous branch scene
when changing branches
```

If rig movement fails after the previous viewpoint has been exited, the
navigation manager restores the previous viewpoint and its media.

## StoryNavigationManager

A central `StoryNavigationManager` coordinates runtime navigation.

Its responsibilities include:

- Tracking the active story.
- Tracking the active branch.
- Tracking the active viewpoint.
- Loading branch scenes additively.
- Avoiding unnecessary scene reloads.
- Waiting for asynchronous scene loading.
- Validating the viewpoint registry.
- Finding viewpoints by stable ID.
- Exiting the previous viewpoint.
- Moving the camera or XR Origin.
- Entering the destination viewpoint.
- Starting and stopping viewpoint media.
- Unloading the previous branch scene after successful navigation.
- Reporting missing branches, scenes or viewpoints.
- Preventing simultaneous conflicting navigation requests.
- Tracking session-only viewpoint progress and notifying the UI when progress changes.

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
Centre = Shared Origin
One radial direction = One Branch
One circular item = One Viewpoint
One label at the outer end = Branch title
```

The Shared Origin occupies distance zero. Viewpoints are positioned progressively farther from the centre as focalisation deepens within a perspective.

Viewpoints in the same branch are positioned progressively farther from the
centre:

```text
angle = startAngle + branchIndex × angularStep

distance = initialRadius + viewpointIndex × depthSpacing
```

The Shared Origin item may contain:

- A thumbnail.
- The Shared Origin title.
- A button linked to `NavigateToOrigin()`.

Each viewpoint item may contain:

- A circular thumbnail.
- The viewpoint title.
- A button linked to the branch and viewpoint IDs.
- A progress overlay (`ProgressDim`) placed over the thumbnail.

The progress overlay represents the current session state:

```text
NotVisited -> transparent
Partial    -> semi-transparent grey
Completed  -> semi-transparent green
```

`ProgressDim` should have `Raycast Target` disabled so that it does not block
button interaction.

The branch label is placed beyond the final viewpoint item on its radial
direction.

A semi-transparent dark `Image` may be placed behind the radial menu to improve
thumbnail and label readability. Disable `Raycast Target` on that image unless
it is intended to block interaction.

The radial layout is visual only. It does not define the viewpoint position
inside the branch scene.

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

## Shared Origin Scene

The experience starts directly in the Shared Origin scene.

The scene contains both the common narrative state and a persistent root for global runtime systems.

Recommended hierarchy:

```text
SharedOrigin.unity
├── PersistentStorySystem
│   ├── StoryNavigationManager
│   ├── StoryRigMover
│   ├── XR Origin or Camera Rig
│   ├── PersistentStoryUI
│   │   ├── Canvas
│   │   │   ├── BackgroundOverlay
│   │   │   └── RadialMenu
│   │   └── EventSystem
│   └── ApplicationServices
│
└── SharedOrigin
    ├── Environment
    ├── StoryContent
    ├── Lighting
    ├── Audio
    ├── OriginAnchor
    │   └── StoryOriginAnchor
    └── OriginMedia
        ├── StoryOriginMediaController
        └── StoryViewpointMediaController
```

`PersistentStorySystem` is moved to `DontDestroyOnLoad` so global XR, navigation and UI infrastructure survives when the Shared Origin scene is unloaded.

The Shared Origin narrative content remains scene-local and is unloaded when the user enters a branch.

When returning to the Shared Origin, the navigation manager loads its scene additively, resolves the `StoryOriginAnchor`, moves the XR Origin or camera rig, activates the optional origin media and unloads the previous branch scene.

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

## Build Profile

All branch scenes must be included in the active Unity Build Profile.

```text
File
> Build Profiles
```

Add the Shared Origin scene and every branch scene.

---

## Suggested Script Architecture

```text
StoryDefinition.cs
StoryOriginDefinition.cs
StoryBranch.cs
StoryViewpointDefinition.cs
BranchSceneMetadata.cs
StoryOriginAnchor.cs
StoryViewpoint.cs
StoryViewpointRegistry.cs
StoryViewpointMediaController.cs
StoryViewpointProgress.cs
StoryOriginMediaController.cs
StoryNavigationRequest.cs
StoryNavigationManager.cs
StoryRigMover.cs
StoryOriginButton.cs
StoryViewpointButton.cs
StoryBranchLabel.cs
StoryRadialMenuGenerator.cs
PersistentStorySystem.cs
```

Editor tools may include:

```text
StoryBranchSceneGenerator.cs
StorySceneGenerationUtility.cs
StoryBuildProfileUtility.cs
StoryRadialMenuGeneratorEditor.cs
StoryViewpointProgressPrefabSetup.cs
```

## Runtime Workflow

```text
Application starts
        │
        ▼
Shared Origin scene initialises
        │
        ▼
PersistentStorySystem moves global systems
to DontDestroyOnLoad
        │
        ▼
StoryNavigationManager resolves
the Shared Origin state
        │
        ▼
XR Origin or camera rig moves
to StoryOriginAnchor
        │
        ▼
Shared Origin media starts
when configured
        │
        ▼
Radial menu is generated or rebound
        │
        ▼
User selects a viewpoint
        │
        ▼
Shared Origin media stops and resets
        │
        ▼
Destination branch scene is loaded if required
        │
        ▼
Destination viewpoint is located
        │
        ▼
XR Origin or camera rig is moved
        │
        ▼
Destination viewpoint enters
and starts its media from the beginning
        │
        ▼
Viewpoint progress becomes Partial
and its radial-menu overlay becomes grey
        │
        ├── Narration finishes:
        │       Progress becomes Completed
        │       Overlay becomes green
        │
        └── User leaves early:
                Progress remains Partial
        │
        ▼
Shared Origin scene is unloaded
        │
        ├── Same branch:
        │       Move without reloading the scene
        │
        ├── Different branch:
        │       Load the destination branch
        │       Then unload the previous branch
        │
        └── Return to Shared Origin:
                Load SharedOrigin additively
                Move to StoryOriginAnchor
                Enter Shared Origin media
                Unload the previous branch
```

## Recommended Authoring Workflow

```text
1. Create a StoryDefinition.
2. Define the story metadata.
3. Add one Branch per perspective or stakeholder.
4. Add viewpoint metadata to each Branch.
5. Create or generate one Unity scene for each Branch.
6. Assign each branch scene in the StoryDefinition.
7. Open each branch scene.
8. Create matching StoryViewpoint GameObjects.
9. Position and rotate the viewpoints visually.
10. Add StoryViewpointMediaController where viewpoint media is required.
11. Assign audio, Animators, Timelines, particles and active objects.
12. Assign the viewpoint's narration `AudioSource` to `Narration Audio`.
13. Disable Play On Awake on controlled media and disable Loop on the narration used for completion.
14. Ensure the viewpoint-button prefab contains `ThumbnailBorder/ThumbnailMask/ProgressDim`.
15. Configure the Shared Origin scene.
16. Configure `PersistentStorySystem` and the optional Shared Origin media.
17. Configure and generate the radial menu.
18. Add the Shared Origin and branch scenes to the active Build Profile.
19. Test navigation within the same Branch.
20. Test navigation between Branches.
21. Verify transparent -> grey -> green viewpoint progress behaviour.
22. Verify that media stops, resets and restarts on re-entry.
23. Create and test a standalone build.
```

## Terminology

| Term | Meaning |
|---|---|
| Story | Complete multiperspective narrative |
| Shared Origin | Common least-focalised narrative state shared by all perspectives |
| Branch | One stakeholder or thematic perspective |
| Branch Scene | The Unity scene assigned to a branch |
| Viewpoint | A spatial observation position inside a branch scene |
| Viewpoint Definition | Narrative metadata stored in `StoryDefinition` |
| StoryViewpoint | Scene component defining the actual spatial transform |
| StoryOriginAnchor | Scene component defining the Shared Origin navigation transform |
| Navigation Manager | Runtime component that loads narrative scenes and activates the Shared Origin or viewpoints |
| Radial Menu | UI representation of the Shared Origin, branches and viewpoints |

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
