# Nikil content cleanup review

Date: 2026-09-10  
Scope: `Assets/ProjectWork/Nikil`  
Status: Findings and recommendations; cleanup has not been implemented.

## Review basis

This review inspected the Nikil C# scripts, scene, prefabs, editor tooling,
and documentation. Serialized asset references and relevant C# usages were
searched across the project. No Unity Play Mode validation was performed.

The main cleanup targets are prefab-based generation data, the minimap
implementation, and unused copied player assets. Absence of serialized
references identifies deletion candidates, not proof that an asset has no
authoring value or external use. Recheck references before deletion and remove
each deleted Unity asset's corresponding `.meta` file alongside it.

## Current architecture

- `RoomGenerator` creates an in-memory map; it does not instantiate rooms.
- The scene displays one `Prefabs/room2.prefab` instance.
- `RoomNavigator` applies the current generated node's present and connected
  door masks to that visible room.
- Connected doors become unlocked triggers; unconnected present doors remain
  solid.
- Navigation requires a continuous 0.4-second stay in the trigger.
- Transitions disable player input and movement, fade in, apply the next room,
  center the player on X/Z while preserving height, fade out, and restore input.
- The minimap follows the navigator's current grid position.

## 1. Unreferenced asset removal candidates

The following local assets had no serialized references in the scan:

| Directory | Candidates |
| --- | --- |
| `Player/Protagonist/` | `Hit1.anim`, `Hit2.anim`, `Punch1.anim`, `Run.anim`, `Scene.anim` |
| `Player/Protagonist/` | `protagonistAvatar.asset` |
| `Player/Protagonist/` | `Face.mat`, `FaceMaterial.mat`, `protagonist.mat`, `protagonist Variant.mat` |
| `Player/Protagonist/` | `face_albedo.png`, `face_emission.png`, `pallette.png` |
| `Player/Protagonist/text1/` | `Face.mat`, `Robot_Material.mat` |

The local animator controller references animation assets under
`ProjectWork/Chakradhari/Assets/Protagonist`, and the player prefab references
materials under that folder's `text1/` directory. The corresponding local
copies listed above are unused by those references.

Keep the local `protagonist.fbx`, `protagonist.controller`, and `Player.prefab`:
they are referenced. Removing unused copies does not remove the player's
dependency on Chakradhari assets. If self-contained player content is desired,
rewiring those dependencies is a separate decision.

Other candidates:

- `Blender/room.blend1`: Blender backup; removable if no longer needed.
- `.superpowers/sdd/`: historical task briefs, reports, and review diffs.
- `.code-review-graph/`: generated review cache.
- Historical plans/specifications in `docs/superpowers/`: archive or
  consolidate. Some describe pressing `I`, proximity checks, and spawning
  beside the opposite door, which do not match the current implementation.

Keep `Blender/room.blend` as editable source unless deliberately retiring it.
Lack of runtime references does not make authoring source obsolete.

## 2. Obsolete visible-room assets that still have dependencies

Do not delete these yet:

- All 15 layout prefabs under `Rooms/`.
- `Rooms/RoomLibrary.asset`.
- `Scripts/RoomLibrary.cs`.
- `Blender/room.fbx`, referenced by the legacy room prefabs.

The legacy prefabs are obsolete as visible rooms, but the generator still
reads them for door masks, room classification, and selection weights. The
scene also references a legacy starting-room prefab.

Recommended prerequisite: replace prefab-based generation inputs with plain
room-layout data and update the scene references. After migration, recheck
dependencies before deleting the legacy prefab/library/model chain. Keep
`room2.prefab` and its referenced model.

## 3. Overcomplicated implementations

| Area | Finding | Recommended simplification |
| --- | --- | --- |
| `Scripts/RoomMinimap.cs` | Recreates markers and connections when only the current grid position changes. | Build the graph once; update the previous/current marker styles. |
| `Scripts/RoomMinimap.cs` | World-space canvas preview and separate gizmo rendering duplicate layout and connection logic. | Keep one editor preview implementation. |
| `Scripts/RoomMinimap.cs` | Initializes from both `Awake` and `OnEnable`; enabling also destroys and recreates the canvas. | Use one explicit setup/cleanup lifecycle. |
| `Scripts/Room.cs` and `RoomNavigator.cs` | Applying a room unlocks all present doors and updates them, then applies connected doors and updates them again. | Apply present and unlocked masks together once. |
| `Scripts/FadeTransition.cs` | Six public fade methods; current external callers use only parameterless fade-in/out. | Reduce the public API unless the additional options have intended consumers. |
| `Scripts/Editor/RoomDoorsDrawer.cs` | Custom checkbox UI for a flags enum. | Optional removal if the normal flags selector is sufficient. |

## 4. Behavioral and design issues

### Door timer lifecycle is incomplete

`RoomDoorTrigger` has no disable cleanup. If its GameObject deactivates during
the hold coroutine, the stored coroutine handle can remain non-null and prevent
a fresh timer on reactivation. Clear the timer handle and occupancy/hold state
when the door disables. This is a code-level risk, not a reproduced Play Mode
result from this review.

### A rejected transition requires reentry

After the hold expires, navigation is attempted once. `OnTriggerStay` only
sets `playerInside`; it does not retry a rejected request. Define retry behavior
while the player remains inside after completing the hold, without carrying a
request into another room or allowing navigation after exit.

### Enemy spawning is disconnected from navigation

`EnemySpawner` runs at scene startup. Navigation neither clears nor respawns
enemies, so the same spawned objects remain across logical rooms. Decide whether
this is a scene-level placeholder or implement a per-room enemy lifecycle.
The spawner and `TempEnemy.prefab` are currently referenced, not dead assets.

### Inspector geometry is misleading

`RoomEditor` displays `RoomCollider` dimensions and door transform positions.
The collider is not authoritative visible-room geometry. In `room2`, door
transforms share the origin while their geometry and collider centers are
offset, so the displayed transform positions do not locate the doorways.
Remove the obsolete diagnostics or derive them from the actual intended
geometry.

### Inspector redraws mutate room objects

`RoomEditor.OnInspectorGUI()` calls `ApplyDoorConfiguration()` on every draw,
even when no value changes. Apply configuration on actual edits rather than
each repaint.

### Minimap preview owns generation side effects

The minimap calls `Generate()` in edit mode. Existing generation refuses to run
twice, so changing generator settings does not rebuild an existing map and can
leave the preview stale. Give generation and preview refresh explicit ownership.

### Cardinal offsets can contradict each other

Four independently editable offsets allow inconsistent north/south and
east/west relationships. The generator does not validate their opposites.
Use fixed cardinal directions unless configurability is needed; otherwise
validate the relationships.

### Navigation has no interruption recovery

Player input and movement are restored only at the normal end of the transition
coroutine. An interrupted transition can leave controls disabled. Add lifecycle
cleanup appropriate to how navigation can be stopped, and preserve prior enabled
states where needed.

### Persistent fade singleton needs a defined purpose

`FadeTransition` uses `DontDestroyOnLoad`, although room navigation does not
load scenes. Keep persistence only if the overlay intentionally belongs to a
cross-scene service; otherwise use scene ownership.

## 5. Small code cleanup candidates

- `GeneratedRoomData.RoomType`: stored but no consumers were found.
- `Room.RoomCollider` and the four public door-reference getters: no C#
  consumers were found. This does not imply their serialized backing fields
  are all removable.
- `RoomMinimap.GetRoomColor()`: only returns `roomColor`; inline the field access.
- `originOutlineColor` and `originOutlineThickness`: now style the current
  room, so rename them while preserving serialized values.
- `Room.Opposite()`: depends only on a direction, not a component instance;
  move it to shared direction logic when removing prefab-based generation.

`GetDoorPosition()` and `GetRoomSize()` are still called by `RoomEditor`.
Remove or replace those inspector consumers before deleting the methods.
Editor scripts also use attribute-based discovery, so absence of serialized
references alone is not evidence that they are unused.

## Recommended cleanup order

1. Fix door timer lifecycle and rejected-request handling.
2. Replace generation's legacy prefab dependencies with room-layout data.
3. Simplify minimap updates and editor preview ownership.
4. Remove confirmed unused copied assets and retire legacy assets after migration.
5. Consolidate stale documentation and remove disposable tooling artifacts.
6. Resolve the enemy lifecycle and transition interruption behavior before
   extending room gameplay.

Validate behavior in Unity after implementation. This document records findings;
it does not claim that the proposed changes have been implemented or tested.
