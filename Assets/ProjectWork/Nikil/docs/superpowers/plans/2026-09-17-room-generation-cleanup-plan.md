# Room Generation Cleanup Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task with verification checkpoints. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Complete the approved cleanup review by removing prefab-based generation dependencies, fixing navigation/lifecycle risks, simplifying minimap/editor behavior, and retiring confirmed unused assets safely.

**Architecture:** Add a plain `RoomLayout` value and `RoomLayoutLibrary` asset for generation-only door-mask data. `RoomGenerator` creates the same in-memory `GeneratedRoomData` map and `RoomNavigator` continues driving one visible `room2` room. Runtime and editor cleanup will be applied after the data migration is independently reference-checked.

**Tech Stack:** Unity C#, Unity YAML scene/prefab/ScriptableObject serialization, Unity Input System, Unity UI.

## Global Constraints

- Modify only `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- Keep every Unity `.meta` file beside its asset.
- `RoomGenerator` must create only an in-memory `GeneratedMap` and must not instantiate room prefabs.
- Keep one visible room that updates from the generated map and player current room.
- Do not use `RoomCollider` as visible-room geometry.
- Do not add a test framework or commit changes without explicit approval.

## File Map

- Create `Scripts/RoomLayout.cs`: serializable door-mask layout value and derived room classification/weight helpers.
- Create `Scripts/RoomLayoutLibrary.cs`: ScriptableObject holding plain layout values.
- Create `Rooms/RoomLayoutLibrary.asset` and its `.meta`: migrated 15 layout entries and start-layout index.
- Modify `Scripts/Room.cs`: shared door calculations, one room-state application path, and removal of generation/editor-only geometry accessors after consumers are removed.
- Modify `Scripts/RoomGenerator.cs`: consume `RoomLayoutLibrary`, generate data without `Room` prefab references, and use fixed cardinal offsets.
- Modify `RoomGen.unity`: replace legacy generation references with the new layout library while preserving generation settings and visible-room references.
- Modify `Scripts/RoomDoorTrigger.cs`, `Scripts/RoomNavigator.cs`, `Scripts/FadeTransition.cs`, and `Scripts/EnemySpawner.cs`: lifecycle, retry, interruption, fade ownership, and logical-room enemy reset.
- Modify `Scripts/RoomMinimap.cs`: one lifecycle, cached graph/layout, and shared runtime/editor layout calculation.
- Modify `Scripts/Editor/RoomEditor.cs`: remove misleading geometry diagnostics and repaint mutation.
- Delete `Scripts/Editor/RoomDoorsDrawer.cs` and its `.meta` after checking the standard flags field.
- Delete confirmed unused copied player assets, `Blender/room.blend1`, legacy `Rooms/*.prefab`, `Rooms/RoomLibrary.asset`, `Scripts/RoomLibrary.cs`, `Blender/room.fbx`, generated review artifacts, and matching `.meta` files only after reference scans.
- Add a documentation archive index under `docs/` for superseded plans/specs.

---

### Task 1: Migrate generation inputs from prefabs to plain layout data

**Files:**
- Create: `Scripts/RoomLayout.cs`
- Create: `Scripts/RoomLayoutLibrary.cs`
- Create: `Rooms/RoomLayoutLibrary.asset` and `Rooms/RoomLayoutLibrary.asset.meta`
- Modify: `Scripts/Room.cs`
- Modify: `Scripts/RoomGenerator.cs`
- Modify: `RoomGen.unity`
- Inspect only: `Rooms/*.prefab`, `Rooms/RoomLibrary.asset`

**Interfaces:**
- `RoomLayout` exposes serialized `RoomDoors Doors` and read-only derived `RoomType Type` and `float SpawnWeight`.
- `RoomLayoutLibrary` exposes `RoomLayout[] Layouts` and `int StartLayoutIndex`.
- `GeneratedRoomData` constructor becomes `GeneratedRoomData(RoomDoors doors, Vector2Int gridPosition, int depth)`.
- `RoomGenerator.GetGridOffset(RoomDoors)` returns fixed offsets: north `(0,1)`, south `(0,-1)`, east `(1,0)`, west `(-1,0)`.

- [ ] **Step 1: Capture the old layout data before changing references.**

  Run:

  ```bash
  for file in Rooms/*.prefab; do rtk rg -n -m 1 "m_Name:|roomDoors:" "$file"; done
  rtk rg -n "roomLibrary:|startRoomPrefab:|northGridOffset:|southGridOffset:|eastGridOffset:|westGridOffset:" RoomGen.unity
  ```

  Expected: the 15 masks are `e=4`, `ew=12`, `n=1`, `ne=5`, `new=13`, `ns=3`, `nse=7`, `nsew=15`, `nsw=11`, `nw=9`, `s=2`, `se=6`, `sew=14`, `sw=10`, `w=8`; the old start layout is `n` and offsets are the four cardinal defaults.

- [ ] **Step 2: Add the plain layout types.**

  Implement `RoomLayout` with a serialized `RoomDoors doors` field and these derived members:

  ```csharp
  public RoomDoors Doors => doors;
  public RoomType Type => Room.GetRoomType(doors);
  public float SpawnWeight => Room.GetSpawnWeight(Type);
  ```

  Implement `RoomLayoutLibrary` as a `CreateAssetMenu` ScriptableObject with serialized `RoomLayout[] layouts` and `int startLayoutIndex`, plus read-only public accessors.

- [ ] **Step 3: Move shared room calculations into `Room`.**

  Add static overloads in the existing `Room Calculations` region:

  ```csharp
  public static RoomType GetRoomType(RoomDoors doors)
  public static float GetSpawnWeight(RoomType roomType)
  public static RoomDoors Opposite(RoomDoors door)
  ```

  Keep the instance `GetRoomType()` and `GetSpawnWeight()` wrappers only until all prefab-generation consumers are removed, then delete those wrappers with the obsolete geometry getters. `RoomCollider` remains serialized only where the visible prefab requires it; it is not used by generation or inspector diagnostics.

- [ ] **Step 4: Convert `GeneratedRoomData` and generator candidate logic.**

  Remove `RoomPrefab` and unused `RoomType` storage from `GeneratedRoomData`; store only `Doors`, `GridPosition`, `Depth`, `ConnectedDoors`, and `TerminatedDoors`. Change candidate selection to use `RoomLayout` values and replace each prefab call with `candidate.Doors`, `candidate.Type`, `candidate.SpawnWeight`, or `Room.Opposite(...)`.

- [ ] **Step 5: Create the migrated library asset and update the scene.**

  Serialize the 15 masks from Step 1 in the old library order, set `startLayoutIndex` to the `n` entry, and replace `roomLibrary`/`startRoomPrefab` scene fields with the new library reference and index-based start selection. Remove the four offset fields from the scene YAML after the script no longer declares them.

- [ ] **Step 6: Verify the migration before deleting anything.**

  Run:

  ```bash
  rtk rg -n "RoomPrefab|RoomLibrary|startRoomPrefab|roomPrefabs|Rooms/|room\.fbx" Scripts RoomGen.unity Rooms
  rtk git diff --check
  ```

  Expected: no runtime generator dependency remains on a `Room` layout prefab; the only remaining room prefab usage is the visible room/prefab content. Do not delete legacy assets until Task 5.

---

### Task 2: Fix door navigation, transition interruption, and enemy lifecycle

**Files:**
- Modify: `Scripts/Room.cs`
- Modify: `Scripts/RoomDoorTrigger.cs`
- Modify: `Scripts/RoomNavigator.cs`
- Modify: `Scripts/FadeTransition.cs`
- Modify: `Scripts/EnemySpawner.cs`
- Modify: `RoomGen.unity` only if serialized component fields need updating

**Interfaces:**
- `Room.SetDoorState(RoomDoors presentDoors, RoomDoors unlockedDoors)` applies all door objects once.
- `EnemySpawner.ResetForRoom()` destroys only instances spawned by this spawner and respawns from its existing spawn configuration.
- `FadeTransition.FadeIn()` and `FadeTransition.FadeOut()` remain the only public fade methods.

- [ ] **Step 1: Add door-trigger disable cleanup and retry state.**

  Add `OnDisable()` that stops `holdCoroutine`, nulls its handle, and resets `playerInside`, `navigationStarted`, and `holdComplete`. In `WaitForHoldDuration()`, after `TryStartNavigation()` returns without starting navigation, clear `holdComplete` and start a fresh hold only while `playerInside` remains true. Never start or continue a retry after `OnTriggerExit` or `OnDisable`.

- [ ] **Step 2: Collapse visible-room door application to one call.**

  Add `Room.SetDoorState(presentDoors, unlockedDoors)` that assigns both masks and calls the existing per-door `SetDoorState` methods once. Update `RoomNavigator.ApplyRoom()` to call it once. Keep `SetDoors`/`SetUnlockedDoors` only if existing serialized/editor callers require them; otherwise remove them after `rg` confirms there are no callers.

- [ ] **Step 3: Make transitions restore prior component state.**

  Before disabling movement, store `playerInput.enabled` and `playerController.enabled`. Restore those values in a single cleanup method called after fade-out and from `OnDisable()`. `OnDisable()` must stop the transition coroutine, clear `isTransitioning`, and restore controls without leaving a partially faded overlay or stale navigation state.

- [ ] **Step 4: Make fade ownership scene-local and reduce its API.**

  Remove `DontDestroyOnLoad(gameObject)` and any overloads not referenced by the scene. Keep singleton duplicate protection and parameterless `FadeIn()`/`FadeOut()` using inspector defaults. Ensure `OnDestroy()` clears `Instance`.

- [ ] **Step 5: Add explicit per-logical-room enemy reset.**

  Track spawned instances in `EnemySpawner`, add `ResetForRoom()` that destroys those instances and invokes the existing validation/spawn routine, and call it after `RoomNavigator.ApplyRoom()` for initialization and successful transitions. Do not alter enemy prefabs or add room-specific configuration.

- [ ] **Step 6: Verify the runtime code statically.**

  Run:

  ```bash
  rtk rg -n "FadeIn\(|FadeOut\(|DontDestroyOnLoad|SetDoors\(|SetUnlockedDoors\(|ResetForRoom|OnDisable|holdCoroutine" Scripts RoomGen.unity
  rtk git diff --check
  ```

  Expected: no caller uses removed fade overloads; room application has one door-state call; disable paths restore controls and clear trigger state.

---

### Task 3: Simplify minimap graph and preview ownership

**Files:**
- Modify: `Scripts/RoomMinimap.cs`

**Interfaces:**
- A generated map build creates cached marker positions, connection geometry, and marker objects once.
- `UpdateCurrentMarker(Vector2Int)` changes only current/previous marker visuals.
- `RebuildScenePreview()` is the only edit-mode preview rebuild entry point.

- [ ] **Step 1: Remove duplicate initialization paths.**

  Keep one setup method called from `OnEnable`; remove the separate `Awake` initialization and avoid destroying/recreating a canvas on every enable unless the owned canvas is stale. Keep `OnDestroy()` as the sole normal cleanup path and make cleanup clear all cached references and flags.

- [ ] **Step 2: Separate static graph build from current-room styling.**

  Refactor `BuildMinimap()` into static graph/layout creation plus marker-style initialization. Store marker UI objects by `Vector2Int` and update only the old/current entries when `RoomNavigator.CurrentGridPosition` changes. Do not rebuild connections for a position-only change.

- [ ] **Step 3: Share map geometry between canvas and gizmo preview.**

  Extract bounds, cell size, center, and marker-position calculations into one helper returning the positions and dimensions used by both `BuildMinimap()` and `OnDrawGizmos()`. Keep the existing gizmo rendering but remove its independent marker-position calculation.

- [ ] **Step 4: Remove trivial style indirection and rename current-room fields.**

  Inline `GetRoomColor()` field access. Rename `originOutlineColor` and `originOutlineThickness` to current-room terminology while preserving serialized values through `FormerlySerializedAs` attributes.

- [ ] **Step 5: Verify minimap ownership and references.**

  Run:

  ```bash
  rtk rg -n "Initialize\(|BuildMinimap\(|RebuildScenePreview|GetRoomColor|originOutline|mapBuilt|previewDirty" Scripts/RoomMinimap.cs
  rtk git diff --check
  ```

  Expected: one initialization path, one preview rebuild path, and no full graph rebuild when only the navigator position changes.

---

### Task 4: Simplify room inspector and custom drawer

**Files:**
- Modify: `Scripts/Editor/RoomEditor.cs`
- Delete: `Scripts/Editor/RoomDoorsDrawer.cs` and `Scripts/Editor/RoomDoorsDrawer.cs.meta`
- Modify: `Scripts/Room.cs` after Task 1 removes editor consumers

- [ ] **Step 1: Remove misleading inspector output.**

  Delete the collider-size and local door-transform sections from `RoomEditor`. Keep only door mask, derived room type, and spawn weight information that comes from the room’s door mask.

- [ ] **Step 2: Stop repaint-time mutation.**

  Remove `room.ApplyDoorConfiguration()` from `OnInspectorGUI()`. Leave `Room.OnValidate()` as the edit-time synchronization hook; only call configuration explicitly from code paths that change runtime state.

- [ ] **Step 3: Remove obsolete `Room` accessors.**

  After `rg` confirms no callers, remove `GetDoorPosition()`, `GetRoomSize()`, `RoomCollider` public getter, and unused public door-reference getters. Keep serialized references required by the visible prefab and door-state application.

- [ ] **Step 4: Confirm standard flags editing before deletion.**

  Inspect the `RoomDoors` field in Unity’s default inspector behavior or confirm from the enum definition that it renders as a flags selector. Delete the custom drawer and `.meta` only after that check.

- [ ] **Step 5: Verify editor references.**

  Run:

  ```bash
  rtk rg -n "GetDoorPosition|GetRoomSize|RoomCollider|NorthDoor|SouthDoor|EastDoor|WestDoor|RoomDoorsDrawer|ApplyDoorConfiguration" Scripts RoomGen.unity Prefabs Rooms
  rtk git diff --check
  ```

  Expected: no editor-only diagnostics depend on non-authoritative geometry and no deleted drawer is referenced.

---

### Task 5: Recheck references and retire obsolete assets/document artifacts

**Files:**
- Delete only after scans: unused `Player/Protagonist/` assets listed in the review and their `.meta` files
- Delete only after scans: `Blender/room.blend1` and `.meta`
- Delete only after Task 1: `Rooms/*.prefab`, `Rooms/RoomLibrary.asset`, `Scripts/RoomLibrary.cs`, `Blender/room.fbx`, and matching `.meta` files
- Delete only after confirmation: `.code-review-graph/` and `.superpowers/sdd/`
- Create: `docs/archive/README.md` (or equivalent index)

- [ ] **Step 1: Re-run serialized and source reference scans.**

  Run:

  ```bash
  rtk rg -n "guid:|Rooms/|room\.fbx|RoomLibrary|protagonistAvatar|Hit1|Hit2|Punch1|Run\.anim|Scene\.anim|FaceMaterial|pallette|blend1" . -g '!docs/superpowers/**'
  ```

  Expected: only the known Chakradhari external references remain for player animation/material dependencies, and no active source/scene/prefab references remain for migrated layout assets.

- [ ] **Step 2: Remove confirmed unused local player copies and Blender backup.**

  Delete exactly the review-listed local animation, avatar, material, texture, and `Blender/room.blend1` files with their sidecar `.meta` files. Do not remove `protagonist.fbx`, `protagonist.controller`, `Player.prefab`, or `Blender/room.blend`.

- [ ] **Step 3: Remove the legacy layout/model chain.**

  Delete the 15 layout prefabs, the old library asset/script, and `Blender/room.fbx` only after Task 1’s new library has been verified and the scan shows no references. Delete matching `.meta` files together.

- [ ] **Step 4: Archive historical plans and remove generated caches.**

  Add an archive index describing which historical plans/specs are superseded by the current room-navigation implementation. Remove `.code-review-graph` and `.superpowers/sdd` only if their contents are confirmed generated review output, not source required by the project.

- [ ] **Step 5: Perform final verification and report Unity validation status.**

  Run:

  ```bash
  rtk rg -n "RoomLibrary|RoomPrefab|roomPrefabs|startRoomPrefab|room\.fbx|RoomDoorsDrawer|GetRoomSize|GetDoorPosition|DontDestroyOnLoad" . -g '!docs/superpowers/**'
  rtk git diff --stat
  rtk git diff --check
  rtk git status --short
  ```

  Expected: no obsolete code references; every deleted Unity asset has its `.meta` deleted; unrelated pre-existing user changes remain untouched. Document that Unity Editor/Play Mode validation is pending if the editor cannot be run in this environment.

## Execution Checkpoints

After each task, inspect the diff and stop if serialized references or compilation-oriented searches show an unexpected dependency. Do not commit at any checkpoint. Once all tasks pass static verification, ask for approval before creating a commit.
