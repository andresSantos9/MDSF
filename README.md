# Multiperspective Data Storytelling Framework (MDSF) Toolkit

This repository contains the prototype developed for the paper:
```text
To add citation
```

A reusable Unity toolkit for authoring immersive stories that present a common topic through multiple stakeholder or thematic perspectives.

The toolkit organises a story around a single **Shared Origin** and a collection of **branches**. Each branch represents a perspective and contains authored **viewpoints** that sample its focalisation continuum. The Shared Origin provides the least-focalised narrative state and belongs to no individual perspective.

Authors define the narrative structure, design the spatial environments, and choose the data representations and audiovisual content associated with each viewpoint. The toolkit manages the organisation of scenes, navigation, media playback and viewpoint progress. The radial navigation interface is generated from the narrative definition.

## Contents

- [Requirements and installation](#requirements-and-installation)
- [Core narrative model](#core-narrative-model)
- [Quick start – creating a new story](#quick-start--creating-a-new-story)
  - [1. Plan the story](#1-plan-the-story)
  - [2. Create the StoryDefinition](#2-create-the-storydefinition)
  - [3. Generate the story scenes](#3-generate-the-story-scenes)
  - [4. Configure the Shared Origin](#4-configure-the-shared-origin)
  - [5. Create the branch viewpoints](#5-create-the-branch-viewpoints)
  - [6. Associate media with viewpoints](#6-associate-media-with-viewpoints)
  - [7. Create the persistent story system](#7-create-the-persistent-story-system)
  - [8. Configure and generate the radial menu](#8-configure-and-generate-the-radial-menu)
  - [9. Configure the Build Profile](#9-configure-the-build-profile)
  - [10. Run the story](#10-run-the-story)
- [Reference architecture](#reference-architecture)
- [Media lifecycle and viewpoint progress](#media-lifecycle-and-viewpoint-progress)
- [Radial interface and practical capacity](#radial-interface-and-practical-capacity)
- [Updating an existing story](#updating-an-existing-story)
- [Troubleshooting](#troubleshooting)
- [Terminology](#terminology)
- [Source code and references](#source-code-and-references)
- [License and citation](#license-and-citation)

## Requirements and installation

| Component | Requirement |
| --- | --- |
| Unity Editor | 6000.4.2f1 (Unity 6.4, version used to develop and test the toolkit) |
| UI | Unity UI (uGUI) and TextMeshPro |
| Scene loading | Unity Scene Management |
| XR | An appropriate XR rig, input system and UI interaction configuration for the chosen headset, when creating a VR experience |

Earlier Unity 6 versions may work but have not been validated against the current toolkit. Older Unity releases are not officially supported.

1. Clone or download the [MDSF repository](https://github.com/andresSantos9/MDSF).
2. In Unity Hub, add the downloaded project folder (the folder containing `Assets`, `Packages` and `ProjectSettings`).
3. Open it with Unity 6000.4.2f1 and allow Unity to import the assets and restore the packages declared by the project.
4. Resolve any compilation errors before creating a story. Import TextMeshPro Essentials if prompted.
5. For an initial desktop setup, a conventional camera and a screen-space Canvas are sufficient. For VR, configure the XR stack appropriate to the target device.

The toolkit separates narrative data, spatial organisation and navigation from device-specific input. A designer can reuse the same narrative structure with a different viewing configuration by supplying the appropriate rig and interaction setup.

### Current implementation

- Story structure stored in a `StoryDefinition` ScriptableObject.
- One Shared Origin scene per story and one Unity scene per branch.
- Spatial viewpoints identified by stable IDs.
- Non-destructive automatic scene generation and scene assignment.
- Additive loading and unloading of narrative scenes.
- Navigation of a conventional camera or XR Origin.
- Generated radial navigation, including a central Shared Origin button, branch labels and optional viewpoint thumbnails and titles.
- Shared Origin and viewpoint-specific audio, animation, Timeline, particle and GameObject control.
- Media stop, reset and restart when revisiting narrative states.
- Session-only viewpoint progress with `NotVisited`, `Partial` and `Completed` states.
- A persistent runtime system for navigation, camera/XR and UI infrastructure.

### What the toolkit generates

| Automatically generated or managed | Authored or configured by the designer |
| --- | --- |
| Shared Origin and branch scene skeletons | Story metadata, perspectives and focalisation levels |
| Scene references in the story definition | Spatial position and orientation of the origin and viewpoints |
| Branch registry and scene metadata | Environments, data representations and media |
| Radial menu buttons and labels from the narrative definition | Persistent system, camera/XR rig, Canvas and interaction modality |
| Navigation, media lifecycle and session progress during runtime | Narration used for progress completion and visual layout adjustments |

The scene generator does not create the individual viewpoint GameObjects or a complete persistent runtime rig. The following workflow includes these manual steps. No modification of the toolkit's navigation scripts is required to author a different story.

## Core narrative model

A story consists of one Shared Origin and a variable number of branches. Each branch has one scene and a variable number of focalisation levels, represented by spatial viewpoints inside that scene.

```text
Story (StoryDefinition)
├── Shared Origin (StoryOriginDefinition)
│   └── SharedOrigin.unity
├── Branch A (StoryBranch)
│   ├── A.unity
│   ├── Viewpoint A1
│   └── Viewpoint A2
├── Branch B (StoryBranch)
│   ├── B.unity
│   ├── Viewpoint B1
│   └── Viewpoint B2
└── Branch C (StoryBranch)
    ├── C.unity
    └── Viewpoint C1
```

The navigation targets are the Shared Origin and a combination of branch ID and viewpoint ID. A viewpoint is a location or observation position within a branch scene. Several viewpoints can share a scene and its environment.

The author determines the degree of focalisation at each viewpoint through data selection, narration, spatial composition and other representational choices. Physical distance from a stakeholder is one possible design choice and can be determined independently of the degree of focalisation.

## Quick start – creating a new story

The following example guides a new author through creating and running an independent story about a city's transition towards low-emission mobility. The same workflow applies to any other topic.

### 1. Plan the story

Choose the topic, the common narrative context, the perspectives and the ordered focalisation levels for each perspective. The example uses three perspectives and two focalisation levels in each branch.

| Branch | First focalisation level | Second focalisation level |
| --- | --- | --- |
| Residents (`residents`) | Neighbourhood air quality (`air-quality`) | Resident's lived experience (`lived-experience`) |
| Commuters (`commuters`) | Travel times and accessibility (`accessibility`) | Commuter's daily journey (`daily-journey`) |
| Local retailers (`retailers`) | Customer access and delivery logistics (`logistics`) | Retailer's everyday experience (`business-experience`) |

The Shared Origin presents the city's transport system and an overview of emissions and the transition. The first level of each perspective contextualises stakeholder-relevant data. The second could convey an individual experience through narration and animation.

For a first execution, simple geometry, different camera positions, text and short audio clips are enough. Detailed environments and more elaborate data representations can be introduced afterwards.

### 2. Create the StoryDefinition

In the Unity Project window:

1. Create a folder for the story's assets, for example `Assets/Multi-perspective_toolkit/StoryDefinitions` or a dedicated story folder.
2. Right-click that folder and choose **Create > Immersive Storytelling > Story Definition**.
3. Rename the asset to `LowEmissionMobilityStory`.
4. Select the asset and fill in its Inspector.

Under **Story Information**, configure:

| Field | Example |
| --- | --- |
| Story Id | `low-emission-mobility` |
| Story Title | Low-Emission Urban Mobility |
| Description | A multiperspective story about urban mobility transitions. |

Under **Shared Origin**, configure the common title, description and optional thumbnail. The scene reference may remain unassigned until the next step.

Under **Story Structure**, expand **Branches** and add three entries. For each branch, configure its stable ID, display title and description. Expand its **Viewpoints** list and add the two entries from the planning table. For each viewpoint, enter its ID, display title, description and optional thumbnail.

For example, the residents branch could contain:

```text
Branch Id: residents
Branch Title: Residents
Viewpoints (ordered)
    [0] Viewpoint Id: air-quality
        Display Title: Neighbourhood air quality
    [1] Viewpoint Id: lived-experience
        Display Title: Resident's lived experience
```

The order of branches determines their order around the radial menu. The order of viewpoints within a branch determines their outward progression, from lower to higher focalisation.

Use stable, unique branch IDs within the story and unique viewpoint IDs within each branch. IDs are matched case-sensitively. Lowercase identifiers with hyphens or underscores are recommended.

Save the asset. Scene-space positions and rotations will be authored in the corresponding Unity scene in later steps.

### 3. Generate the story scenes

1. Save any open untitled scene before generating. Unity cannot create another scene additively while an unsaved untitled scene exists.
2. Select the new `StoryDefinition` asset in the Project window.
3. Right-click and select **Create > Immersive Storytelling > Generate Story Scenes** (also available from the Assets menu when the story asset is selected).
4. Select the folder for the generated scenes. By default the generator suggests a folder under `Assets/Multi-perspective_toolkit/Scenes/Stories` named from the story ID.
5. When prompted, choose whether to add the generated and reused scenes to the active Build Profile. Choose **Add scenes** for an initial setup.
6. Review the generation summary and confirm that the Shared Origin and each branch have a scene assigned in the `StoryDefinition`.

For this example the result should be:

```text
Assets/Multi-perspective_toolkit/Scenes/Stories/low-emission-mobility/
├── SharedOrigin.unity
├── residents.unity
├── commuters.unity
└── retailers.unity
```

The generated Shared Origin scene contains a root with `Environment`, `StoryContent`, `Lighting`, `Audio` and `OriginAnchor`. The branch scenes contain equivalent content containers along with a `Viewpoints` root and `SceneMetadata`.

Existing scenes at the destination paths are reused and assigned to the story. The generator does not overwrite them automatically. Therefore, regenerating scenes will not add missing viewpoint objects to an existing scene or remove its authored content.

If authoring scenes manually, assign the corresponding SceneAsset fields in the `StoryDefinition` and provide the same components described below. The story data also stores scene paths for runtime loading, which are synchronised from the SceneAsset references by the editor implementation.

### 4. Configure the Shared Origin

Double-click the generated `SharedOrigin.unity` to open it.

The generated hierarchy is:

```text
SharedOrigin.unity
└── SharedOrigin
    ├── Environment
    ├── StoryContent
    ├── Lighting
    ├── Audio
    └── OriginAnchor [StoryOriginAnchor]
```

1. Add the common environment under `Environment`. For a minimal example, add a Plane and a cube or other objects to provide visible spatial reference points.
2. Add any common data representations under `StoryContent`, such as the city map, labels or an overview of transport and emissions.
3. Add lighting where appropriate, for example a Directional Light under `Lighting`.
4. Select `OriginAnchor` and set its position and rotation to the intended starting observation pose. A conventional camera can use an anchor approximately 1.6 metres above the floor as an initial example. Adapt to the experience and camera setup.
5. Ensure the `StoryOriginAnchor` component exists and remains enabled. If a separate navigation target is configured, place that target at the intended starting pose.
6. Save the scene.

The Shared Origin does not require a `StoryViewpointRegistry` and has no branch or viewpoint ID.

#### Optional Shared Origin media

To synchronise the common introduction with navigation:

1. Create an empty, active GameObject called `OriginMedia` under `SharedOrigin`.
2. Add both `StoryViewpointMediaController` and `StoryOriginMediaController`.
3. Assign the former component to **Media Controller** on the origin controller (it also resolves a component on the same GameObject automatically).
4. Create the media objects as children of `OriginMedia`, or reference scene-local audio, animations, timelines and particles from the media controller.
5. Use the configuration in [step 6](#6-associate-media-with-viewpoints). Leave **Narration Audio** unassigned for the Shared Origin, since viewpoint completion is tracked for branch viewpoints.
6. Save the scene.

The origin controller starts the content when the experience begins or returns to the Shared Origin, and stops and resets the content when leaving.

### 5. Create the branch viewpoints

Open `residents.unity`, the first generated branch scene. Its initial hierarchy is:

```text
BranchScene
├── Environment
├── StoryContent
├── Lighting
├── Audio
├── Viewpoints [StoryViewpointRegistry]
└── SceneMetadata [BranchSceneMetadata]
```

The generator puts the registry on the `Viewpoints` object and configures the branch scene metadata. Create the actual viewpoints manually:

1. Right-click `Viewpoints` in the Hierarchy and create an empty child named `VP_AirQuality`.
2. Add the `StoryViewpoint` component using **Add Component**.
3. Set its **Viewpoint Id** to `air-quality`, exactly matching the ID in the residents branch of the story definition.
4. Position and rotate the GameObject to define the observation pose. Keep its scale at (1, 1, 1). The camera faces the target's forward direction.
5. Optionally assign a separate **Navigation Target** Transform if the viewpoint GameObject itself should remain at another location. Otherwise its own Transform is used.
6. Repeat for `VP_LivedExperience` with ID `lived-experience`.
7. Add visible environment objects, relevant data representations and suitable lighting.
8. Save the scene.

For a simple test, position the first viewpoint at (0, 1.6, -3) facing a visible object and the second at (3, 1.6, -3), rotating it towards another object. These are illustrative world positions and should be adapted to the scene and rig.

Repeat in `commuters.unity` and `retailers.unity` using the respective IDs from [step 1](#1-plan-the-story). Every authored viewpoint definition must have exactly one corresponding active `StoryViewpoint` component under the appropriate branch registry. Check that the IDs are not duplicated in the same scene.

Each viewpoint's Transform lives in the scene. The radial position of its button is determined by the list order in the story definition and is independent of its position in the 3D world.

> The branch scenes should not contain additional cameras, XR Origins, EventSystems or persistent story menus. Global interaction and navigation infrastructure will be created once in the Shared Origin (step 7).

### 6. Associate media with viewpoints

Media is optional. Navigation can be configured and tested with no media before developing a complete narrative. For each viewpoint that requires controlled content:

1. Select the `StoryViewpoint` GameObject.
2. Add `StoryViewpointMediaController` to the same GameObject.
3. If the `StoryViewpoint` exposes a media-controller reference, assign the component to that field.
4. Create the required media as child objects or use existing scene-local objects, then assign them to the controller.

Example:

```text
Viewpoints [StoryViewpointRegistry]
└── VP_AirQuality [StoryViewpoint, StoryViewpointMediaController]
    └── Media
        ├── Narration [AudioSource]
        ├── Character [Animator]
        ├── Timeline [PlayableDirector]
        ├── Particles [ParticleSystem]
        └── DataVisualisation
```

Configure the controller in the Inspector:

| Field | What to assign |
| --- | --- |
| Audio Sources | All AudioSource components that should start when entering the viewpoint |
| Narration Audio | The non-looping AudioSource whose natural completion determines whether the viewpoint is completed |
| Completion Tolerance | Tolerance near the end of the narration, in seconds (default 0.1) |
| Animator Media | The Animator, optional Enter State, optional Reset State and layer for each controlled animation |
| Playable Directors | Timeline PlayableDirector components |
| Particle Systems | Particle systems to restart on entry and clear on exit |
| Active Objects | Objects that should only be visible or active during this viewpoint |
| Initialize As Inactive | Keep enabled to initialise controlled content in its reset state |

To achieve the intended progress behaviour, add the narration AudioSource to **both Audio Sources and Narration Audio**. The first field causes it to play, and the second monitors its completion. Assign an AudioClip, disable **Play On Awake** and disable **Loop** on that source.

Disable **Play On Awake** for other controlled audio sources, PlayableDirectors and particle systems. For an Animator, an empty Enter State or Reset State uses the controller's default state.

Keep the viewpoint root and its ancestors active. Do not assign the viewpoint root, registry or the controller's own ancestors to **Active Objects**. Assign only the content that should enter and exit its active state. If multiple viewpoints share scene objects, avoid assigning mutually conflicting activation or playback responsibilities.

Designers are free to use data visualisations, environment assets, characters, animations, narration and visual metaphors appropriate to the story. For example, air-quality data could be conveyed through charts or atmospheric effects, while situated experience could be conveyed by narration and an animated character.

See [Media lifecycle and viewpoint progress](#media-lifecycle-and-viewpoint-progress) for detailed runtime behaviour.

### 7. Create the persistent story system

Open the new story's `SharedOrigin.unity` again. The experience starts directly in this scene.

The current scene generator creates the scene-local narrative hierarchy. Create the global runtime hierarchy once in the same scene.

#### 7.1 Create the persistent root

1. In the Hierarchy, create an empty GameObject at **scene root level** called `PersistentStorySystem`. It must be a sibling of `SharedOrigin`.
2. Reset its Transform to position (0, 0, 0), rotation (0, 0, 0) and scale (1, 1, 1).
3. Add the `PersistentStorySystem` component.
4. Create an empty child called `StoryNavigationManager` and add the component of the same name.
5. Create an empty child called `StoryRigMover` and add the component of the same name.
6. Create an empty child called `PersistentStoryUI`.

At runtime the persistent component moves its root GameObject and children to `DontDestroyOnLoad`. It also destroys additional instances of the persistent root, preventing duplication when returning to the Shared Origin scene.

#### 7.2 Set up a camera or XR Origin

For a first desktop story:

1. Under `PersistentStorySystem`, create a Camera (or move the existing camera into the root). Name it `Main Camera`.
2. Tag it `MainCamera` and ensure it has an AudioListener. Keep only one active camera/audio listener for this setup.
3. Select `StoryRigMover` and assign the camera Transform as **Rig Root**. Leave **Head Transform** empty.
4. Disable **Yaw Only** if the conventional camera should follow the full viewpoint rotation, including pitch.

For an XR story:

1. Configure the XR packages, platform, interaction profiles and input actions required by the chosen target device.
2. Place the configured XR Origin (including its tracked camera and controllers) under `PersistentStorySystem`.
3. Assign the entire XR Origin Transform as **Rig Root**.
4. Assign the tracked headset camera Transform as **Head Transform**. The mover compensates for the tracked head's offset so that the camera reaches the authored target.
5. Keep **Yaw Only** enabled for typical standing or room-scale XR experiences. Configure the rig's tracking origin, locomotion and UI interaction as appropriate to the project.

The desktop and XR configurations are alternatives for the same narrative. A given story instance should have one configured navigation rig.

#### 7.3 Configure StoryNavigationManager

Select the `StoryNavigationManager` GameObject.

| Inspector field | Value |
| --- | --- |
| Story Definition | The new `LowEmissionMobilityStory` asset |
| Rig Mover | The `StoryRigMover` component on the persistent root's child |
| Navigation Started / Completed / Failed | Optional UnityEvents for project-specific feedback |

The navigation manager uses these references to locate the initial Shared Origin, load narrative scenes, move the rig and activate or reset scene content.

The expected structure is:

```text
SharedOrigin.unity
├── PersistentStorySystem [PersistentStorySystem]
│   ├── StoryNavigationManager [StoryNavigationManager]
│   ├── StoryRigMover [StoryRigMover]
│   ├── Main Camera (or XR Origin)
│   └── PersistentStoryUI
│       ├── CanvasRadialMenu
│       │   ├── DimBackgorund (optional background image)
│       │   └── RadialMenu [StoryRadialMenuGenerator]
│       └── EventSystem
└── SharedOrigin
    ├── Environment
    ├── StoryContent
    ├── Lighting
    ├── Audio
    ├── OriginAnchor [StoryOriginAnchor]
    └── OriginMedia (optional)
```

The Canvas and EventSystem are configured in the next step. The naming of hierarchy containers is flexible, except for paths and object names required by a particular prefab or component.

### 8. Configure and generate the radial menu

#### 8.1 Instantiate the UI prefab

The repository provides the radial UI prefabs in:

```text
Assets/Multi-perspective_toolkit/Prefabs/UI/
├── CanvasRadialMenu.prefab
├── StoryOriginButton.prefab
├── StoryViewPointButton.prefab
└── SotryBranchLabel.prefab
```

The last filename contains the spelling used in the published repository. Its component is `StoryBranchLabel`.

1. Drag **CanvasRadialMenu.prefab** into the scene as a child of `PersistentStoryUI`.
2. Expand the instance and select its **RadialMenu** child, which already contains `StoryRadialMenuGenerator`.
3. For desktop interaction, keep the Canvas in Screen Space – Overlay mode and ensure that it has a GraphicRaycaster.
4. Ensure exactly one enabled EventSystem exists under the persistent root (for example under `PersistentStoryUI`). If there is none, create one via **GameObject > UI > Event System**. Use the UI input module compatible with the project's configured input system.
5. For XR, adapt the Canvas for the desired interaction. For example, a World Space Canvas requires suitable size, position, event camera and a UI raycaster/input module compatible with the XR interaction setup. Configure the XR controllers or other input modality to interact with UI buttons. These device-specific settings are authored independently of the radial generator.

The published Canvas prefab contains a previously generated menu and may contain a reference to an existing story. Its `Origin Prefab` reference is not assigned in the published version. Update all story-specific references on the new scene instance and regenerate the menu.

#### 8.2 Configure StoryRadialMenuGenerator

In the selected `RadialMenu` object's Inspector, assign:

| Field | Required value |
| --- | --- |
| Story | The new `StoryDefinition` asset |
| Navigation Manager | The persistent `StoryNavigationManager` component |
| Content Root | Optionally assign the RectTransform that will contain the radial layout. Leave empty to use the current object's RectTransform. |
| Item Prefab | `StoryViewPointButton.prefab` (root with RectTransform and StoryViewpointButton) |
| Origin Prefab | `StoryOriginButton.prefab` (root with RectTransform and StoryOriginButton) |
| Branch Label Prefab | `SotryBranchLabel.prefab` (optional, root with RectTransform and StoryBranchLabel) |

Apply the following layout settings according to the Canvas dimensions and the size of the prefab items:

| Setting | Meaning |
| --- | --- |
| Initial Radius | Distance from Shared Origin to the first viewpoint |
| Depth Spacing | Distance between consecutive viewpoints within the same branch |
| Start Angle Degrees | Initial branch angle (90 points upwards) |
| Clockwise | Whether to arrange branches clockwise |
| Rotate Items With Branch | Whether items follow the rotation of their radial direction |
| Branch Label Offset | Additional offset for the outer branch label |
| Keep Branch Labels Horizontal | Keeps perspective titles upright |
| Generate On Start | Enable for runtime generation or leave disabled when the menu is generated and saved in Edit Mode |

Initial Radius, Depth Spacing and Branch Label Offset are measured in the RectTransform coordinate system of the Canvas, rather than metres in the narrative scene. Adjust them visually for the chosen button sizes, number of branches and maximum focalisation levels.

#### 8.3 Generate the menu

1. Open the `StoryRadialMenuGenerator` component context menu (three dots in its Inspector header).
2. Select **Generate Story Radial Menu**.
3. A generated child group called `__GeneratedRadialMenu` should appear. Verify that there is a central Shared Origin button, three branch directions and six viewpoint buttons in this example. The branch labels should appear when their prefab is assigned.
4. Check for overlap, adjust layout values and regenerate if required.
5. Save the Shared Origin scene.

Regeneration replaces the generated hierarchy and binds buttons to the selected story and navigation manager. Keep custom background elements outside the generated hierarchy. The context menu also offers **Bind Generated Story Buttons** to rebind an existing layout and **Clear Generated Story Menu** to remove generated content. If the story structure has changed, regenerate the layout.

With **Generate On Start** disabled, the generator rebinds the existing generated buttons during startup. With it enabled, it creates the menu during startup.

#### 8.4 Configure viewpoint progress indicators

The supplied viewpoint prefab can show progress through a semi-transparent image overlay. Check its hierarchy if the indicators are absent:

```text
StoryViewPointButton
└── ThumbnailBorder
    └── ThumbnailMask
        └── ProgressDim [Image]
```

The image must cover the thumbnail and have **Raycast Target** disabled so that it does not intercept button selection. Use the provided prefab as the starting point for custom button appearances.

An optional dark, semi-transparent background image can improve the readability of thumbnails and labels. Keep its Raycast Target disabled unless it is intentionally used to block other UI interaction.

### 9. Configure the Build Profile

Open **File > Build Profiles** in Unity.

1. Select the desired target and active profile.
2. In its Scene List, ensure all four scenes for the new story are included and enabled.
3. Place this story's `SharedOrigin.unity` first in the scene list for this build.
4. Ensure the branch scenes are still included with the paths referenced in the story definition. Branches are loaded by their scene paths at runtime.

Example order:

```text
0  SharedOrigin.unity
1  residents.unity
2  commuters.unity
3  retailers.unity
```

If the project contains multiple stories, ensure the intended story's Shared Origin is the first enabled scene for the build being produced. Global runtime systems are instantiated in the chosen starting scene. A separate Bootstrap scene is not required in the current architecture.

### 10. Run the story

Save the modified scenes and the story definition. Open the new `SharedOrigin.unity` (preferably on its own in the Editor) and press **Play**.

Verify the following basic behaviour:

- The experience starts at the position and orientation of the Shared Origin's `StoryOriginAnchor`.
- The persistent runtime root is present in the `DontDestroyOnLoad` scene during Play Mode.
- The radial menu displays the correct story and all expected buttons.
- Selecting `Neighbourhood air quality` loads the residents branch and moves the camera to the matching viewpoint.
- Selecting `Resident's lived experience` moves the camera within the same scene without reloading it.
- Selecting a commuter or retailer viewpoint loads the corresponding scene and unloads the previous narrative scene after successful navigation.
- Selecting the central button returns to the Shared Origin without creating duplicate global systems.
- If narration is configured, a visited viewpoint becomes grey and turns green when its assigned narration finishes. Progress resets when Play Mode ends.
- Associated media stops and resets on departure and restarts from the beginning on re-entry.

Once the experience works in the Editor, use the active Build Profile to produce a standalone build for the chosen platform. Test interaction and scene loading on that target device.

## Reference architecture

### Separation of responsibilities

| Element | Responsibility |
| --- | --- |
| `StoryDefinition` (ScriptableObject asset) | The whole narrative, including story metadata, Shared Origin and branches |
| `StoryOriginDefinition` | Common origin metadata, optional thumbnail, SceneAsset and runtime path |
| `StoryBranch` | Perspective metadata, scene reference, runtime scene path and ordered viewpoint definitions |
| `StoryViewpointDefinition` | Narrative metadata for one authored focalisation sample |
| `StoryOriginAnchor` | Observation pose for the Shared Origin |
| `StoryViewpoint` | Stable viewpoint ID, spatial Transform or optional navigation target, and optional media controller |
| `StoryViewpointRegistry` | Resolves viewpoint IDs in the loaded branch |
| `BranchSceneMetadata` | Identifies the story and branch associated with a generated scene |
| `StoryNavigationManager` | Runtime navigation, scene transitions, media lifecycle coordination and progress |
| `StoryRigMover` | Movement of a camera or rig to the target pose |
| `PersistentStorySystem` | Maintains a single global runtime root across scene transitions |
| `StoryRadialMenuGenerator` | Generates and binds the radial UI to a story definition |
| `StoryViewpointButton` | Displays viewpoint metadata, requests navigation and reflects progress |
| `StoryOriginButton` | Displays origin metadata and requests navigation to the Shared Origin |
| `StoryBranchLabel` | Displays the perspective title |
| `StoryViewpointMediaController` | Manages the audiovisual lifecycle and narration-based completion of a viewpoint |
| `StoryOriginMediaController` | Manages content at the Shared Origin using the underlying media controller |

Narrative metadata is stored independently of Unity scene hierarchies. Scene-specific Transforms, environmental assets and media references remain within the corresponding scene. This allows authors to restructure the story, reposition viewpoints and change the manner in which data are represented.

### Scene organisation

The main project paths are:

```text
Assets/Multi-perspective_toolkit/
├── Editor/
│   ├── SceneGeneration/
│   ├── Menu/
│   └── Viewpoints/
├── Runtime/
│   ├── Story/
│   ├── Navigation/
│   ├── Menu/
│   └── Viewpoints/
├── Prefabs/
│   └── UI/
├── Samples/
│   └── NZT/
└── Scenes/
    └── Stories/
```

It is recommended to keep each story's definition, scenes and source media organised separately to avoid modifying the assets of another story. `Samples/NZT` provides a reference case where the relevant assets are present in the repository.

### Navigation model

The radial interface exposes two types of navigation requests:

- `NavigateToOrigin()` returns to the shared narrative state.
- `NavigateTo(branchId, viewpointId)` navigates to a specified spatial viewpoint within the associated perspective.

The `StoryNavigationManager` keeps track of the active narrative state and rejects conflicting requests while a navigation operation is running. It resolves the corresponding scene and viewpoint registry, validates the requested destination, exits the previous media state, moves the rig and enters the destination. If a branch changes, the previous narrative scene is unloaded after successful navigation. Transitions between viewpoints within the same branch do not require reloading its scene.

If rig movement fails after previous viewpoint media has been exited, the navigation manager can restore that viewpoint and its media. Missing story data, invalid scene references, registry errors and missing viewpoints are reported through the console and navigation failure events.

### Runtime workflow

```mermaid
flowchart TD
    Start["Start in SharedOrigin.unity"] --> Persist["Keep global runtime system alive"]
    Persist --> Origin["Resolve origin anchor and start origin media"]
    Origin --> Choose{"Select navigation target"}
    Choose -->|Viewpoint| Branch["Load branch if needed and resolve viewpoint"]
    Choose -->|Shared Origin| Return["Load origin if needed and resolve anchor"]
    Branch --> Move["Exit previous media, move rig and enter destination"]
    Return --> Move
    Move --> Unload["Unload previous narrative scene if different"]
    Unload --> Choose
```

The persistent root survives scene unloading. When the Shared Origin scene is reloaded, its duplicate persistent root is destroyed by the singleton logic, while its scene-local narrative content is retained.

## Media lifecycle and viewpoint progress

### Media lifecycle

The viewpoint media controller activates its assigned content upon entry and restores its initial state upon exit.

| Media type | Enter viewpoint | Exit viewpoint |
| --- | --- | --- |
| AudioSource | Starts at time zero | Stops and rewinds |
| Animator | Rebinds and starts the configured enter/default state | Restores reset/default state and disables Animator |
| PlayableDirector | Evaluates and plays from time zero | Stops and evaluates at time zero |
| ParticleSystem | Clears previous particles and starts | Stops and clears |
| Active Objects | Enables assigned objects | Disables assigned objects |

On re-entry, the complete sequence starts from the beginning. Origin media follows its own entry and exit lifecycle through `StoryOriginMediaController`.

### Viewpoint progress completion

Progress is maintained by `StoryNavigationManager` in memory for the current experience. Viewpoint IDs are scoped by branch.

| State | Meaning | Radial overlay |
| --- | --- | --- |
| `NotVisited` | The viewpoint has not been successfully entered | Transparent |
| `Partial` | The viewpoint has been entered but its narration has not completed | Semi-transparent grey |
| `Completed` | The assigned non-looping narration has reached its natural end | Semi-transparent green |

Leaving early keeps a viewpoint in the Partial state. Revisiting a viewpoint restarts its media, and a Completed viewpoint retains its completed progress even if the user leaves early on a subsequent visit. A viewpoint with no assigned completion narration has no automatic transition to Completed through the current narration-based implementation.

Progress survives additive scene changes within the session. It is discarded when Play Mode or the application stops. It is not stored in a save file.

## Radial interface and practical capacity

The layout reflects the narrative structure:

- The centre represents the Shared Origin.
- Each radial direction represents one branch.
- Each circular item represents a viewpoint, ordered by focalisation.
- The outer label identifies the perspective.

The generator distributes branches evenly around 360 degrees, with an angular step of 360 / number of branches. The distance from the centre for a viewpoint at zero-based index i is:

```text
distance(i) = Initial Radius + i × Depth Spacing
```

The branch-label position is calculated from the branch's number of viewpoints, the radial spacing and the configured label offset.

The current case study accommodated five perspectives and three focalisation levels per perspective. More perspectives reduce the angular separation between branches. More focalisation levels require additional radial space, or closer spacing if the overall dimensions must remain fixed. The resulting density can compromise readability and selection accuracy.

The generator does not specify a fixed maximum number of perspectives in its layout calculation. The practical capacity depends on menu dimensions, target sizes, the narrative structure and interaction modality. The upper usability limit has yet to be established empirically. Adjust the layout and assess the interface on the intended device for each new story.

The radial menu provides one possible interaction design for the MDSF narrative structure. The toolkit's separation of story data and spatial content permits the author to develop other front ends or input modalities using the navigation manager.

## Updating an existing story

- To add a perspective, add a branch to the story definition, use **Generate Story Scenes** to create its scene, configure spatial viewpoints and add the scene to the Build Profile. Existing scenes are reused.
- To add a focalisation level, add its viewpoint definition in the selected branch, then create the corresponding `StoryViewpoint` GameObject manually inside its branch scene.
- To change the spatial position, edit the viewpoint or its navigation target Transform in the branch scene.
- To change content, edit the media or environment in the corresponding scene and update its media controller references if required.
- To change the order, reorder branches or viewpoint definitions in the story asset and regenerate the radial menu.
- To reuse the persistent infrastructure, copy the persistent root from a working story or create a prefab from it for your own project. Place the copy inside the new Shared Origin scene, update the Story Definition and radial generator's Story reference, check device-specific references, and regenerate. Keep scene-specific origin content and branch content outside this root.

The generator reuses assets at the expected scene paths, so explicitly review scene references when renaming IDs or moving scene assets. Keep IDs stable once a story is established.

## Troubleshooting

| Symptom | Checks and resolution |
| --- | --- |
| `Cannot create a new scene additively with an untitled scene unsaved.` | Save any open Untitled scene before using Generate Story Scenes. Unity requires a saved initial scene for additive scene generation. |
| Generate Story Scenes option unavailable | Select a valid StoryDefinition asset in the Project window and ensure scripts compile. |
| Generator reports reused scenes, but there are no viewpoints | It creates scene skeletons, including a branch registry. Viewpoints are created manually as described in step 5. |
| Cannot generate radial menu | Assign Story, Item Prefab and Origin Prefab. Check the required components and RectTransforms on their prefab roots. |
| Radial menu still shows the previous story | Update both the manager's Story Definition and the generator's Story, then regenerate the layout and save the scene. |
| Button is visible but selection does nothing | Check the Navigation Manager reference and regenerate or bind the buttons. Verify the Canvas, active EventSystem, input module and raycasting setup for the device. Ensure decorative overlays do not intercept interaction. |
| Branch scene cannot be loaded | Check its assigned SceneAsset, synchronised scene path and inclusion in the active Build Profile. |
| Requested viewpoint is missing | Check the exact viewpoint ID, active StoryViewpoint GameObject and StoryViewpointRegistry inside the correct branch. |
| Experience fails to start at the Shared Origin | Open the correct Shared Origin first, assign the story to the manager, verify the StoryOriginAnchor and rig mover references. |
| Camera or rig does not move correctly | Check Rig Root, Head Transform, Yaw Only and the authored target pose. For XR, move the XR Origin as the rig root. |
| Menu or rig disappears after a branch change | Ensure global systems are children of the scene-root PersistentStorySystem GameObject and the component is active. |
| Duplicate cameras or EventSystems | Remove redundant global systems from branch scenes. Keep one persistent root, one intended viewing rig and one EventSystem. |
| Media plays before navigation | Disable Play On Awake and enable Initialize As Inactive. Check that the correct media objects are assigned. |
| Viewpoint stays grey after narration | Check that the same narration AudioSource is present in Audio Sources and Narration Audio, has a clip, and is non-looping. Allow it to reach its natural end while the viewpoint is active. |
| Viewpoint status is not visible | Check that ProgressDim exists and is configured on the viewpoint-button prefab, is shown over the thumbnail and does not receive raycasts. |
| Labels or buttons overlap | Increase Initial Radius and Depth Spacing as appropriate, reduce item size, adjust Canvas size and branch-label offset, and assess the input modality. |

## Terminology

| Term | Meaning |
| --- | --- |
| Story | Complete multiperspective narrative |
| Shared Origin | Common least-focalised narrative state shared by all perspectives |
| Branch | A stakeholder or thematic perspective |
| Branch Scene | The Unity scene associated with a branch |
| Focalisation level | A selected sample of the perspective's focalisation continuum |
| Viewpoint | A spatial observation position within a branch scene |
| Viewpoint Definition | Narrative metadata stored in the StoryDefinition |
| StoryViewpoint | Scene component defining the actual spatial pose or navigation target |
| StoryOriginAnchor | Scene component defining the Shared Origin observation pose |
| Navigation Manager | Runtime component coordinating narrative scenes, navigation and active media |
| Radial Menu | UI representation of the Shared Origin, branches and viewpoints |
| Persistent Story System | Global infrastructure that survives narrative scene transitions |



## License and citation

MIT Licence

## Citation

This repository contains the prototype developed for the following paper. If you find the toolkit useful or plan to use it in your research or projects, we kindly encourage you to cite the following reference:

```text
To add citation
```

