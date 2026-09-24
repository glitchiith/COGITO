# Weighted Branch-Budget Enemy Spawning Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use `superpowers:subagent-driven-development` or `superpowers:executing-plans` to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Spawn a weighted group of regular enemies per uncleared room using a budget that increases with depth within each branch, then unlock doors and retain the room's cleared state.

**Architecture:** `RoomGenerator` adds branch-local depth while retaining global depth for map generation. `RoomNavigator` passes branch depth to `EnemySpawner`, locks doors, and records completion on `GeneratedRoomData`. `EnemySpawner` repeatedly selects affordable profiles by weight, grounds each spawn with a raycast, and watches spawned objects until their existing death cleanup destroys them.

**Tech Stack:** Unity C#, `MonoBehaviour`, `ScriptableObject`, `AnimationCurve`, Unity scene serialization.

**Spec:** `docs/superpowers/specs/2026-09-20-enemy-layer-redesign-design.md`

## Global Constraints

- Use the existing `difficultyScore` as that profile's budget cost; do not add a second cost field.
- The room-budget curve takes integer `BranchDepth` as input and returns budget points as output.
- Profile selection probability is proportional to weight among profiles that fit the remaining budget and cap.
- No authored encounter recipes, fixed enemy count, or wave system.
- No changes to enemy AI, damage, health, or stun behavior.
- Keep all updates inside `Assets/ProjectWork/Nikil` and preserve Unity `.meta` files.
- Do not add or run tests unless explicitly requested.
- Do not commit changes without explicit user approval.
- Leave current profile weights, costs, caps, and curve balance values unchanged; they are currently zero and require designer tuning before enemies can spawn.

## Review Focus

- Branch boundaries: main continuation increments branch depth, and each side-branch start resets it to zero. Inspect every `GeneratedRoomData` construction in Task 1.
- Missing or empty budget curve: selection produces no group and the room opens safely. Inspect Task 2's no-spawn result.
- Zero weights, non-positive costs, missing prefabs, and exhausted caps: none become candidates or cause an endless selection loop. Inspect Task 2's eligibility filter.
- Budget below every eligible profile cost: no enemy is created and the room does not stay locked. Inspect Task 2 and Task 3's false return path.
- Missed ground raycasts and delayed enemy destruction: failed placements do not spend budget; doors unlock once after the last spawned object is destroyed. Inspect Task 2 tracking and Task 3 callback use.

---

## File Map

- Modify `Scripts/Rooms/RoomGenerator.cs`: add branch-local depth to generated room data at every construction path.
- Modify `Scripts/Enemies/EnemySpawner.cs`: extend the existing single-enemy spawn path with a weighted, budget-limited group path and multi-object tracking.
- Modify `Scripts/Rooms/RoomNavigator.cs`: route regular rooms through the budgeted path while preserving the existing single-profile path for rooms marked as boss rooms.
- Inspect `RoomGen.unity` and `Prefabs/EnemyProfiles.asset`: preserve the current references, raycast settings, and unconfigured tuning values.
- Do not modify enemy scripts or prefabs outside `Assets/ProjectWork/Nikil`.

### Task 1: Add branch-local depth to generated rooms

**Files:**
- Modify: `Scripts/Rooms/RoomGenerator.cs`

**Interfaces:**
- Consumes: existing `RoomConnection.IsBranch` and `GeneratedRoomData.Depth`.
- Produces: `GeneratedRoomData.BranchDepth` and a four-argument constructor `GeneratedRoomData(RoomDoors doors, Vector2Int gridPosition, int depth, int branchDepth)`.

- [ ] **Step 1: Add the branch-depth property and constructor argument.**

  Add `public int BranchDepth { get; }` beside `Depth`. Assign the constructor's
  `branchDepth` parameter to it. Keep `Depth` unchanged because maximum-depth
  and termination logic still use global depth.

- [ ] **Step 2: Set branch depth on every construction path.**

  Use branch depth `0` for the generated start room and the fallback start room.
  In the straight fallback path, use `roomIndex` for each successive room. In
  `TryPlaceCandidate`, pass this value as the fourth constructor argument:

  ```csharp
  int branchDepth = connection.IsBranch
      ? 0
      : sourceRoom.BranchDepth + 1;
  ```

  When `MarkEndingBossRoom` replaces the final `GeneratedRoomData`, copy
  `endingRoom.BranchDepth`. Do not change how any path calculates `Depth`.

- [ ] **Step 3: Inspect all generated-room construction sites.**

  Run:

  ```bash
  rtk rg -n -A5 "new GeneratedRoomData|BranchDepth" Scripts/Rooms/RoomGenerator.cs
  rtk git diff --check
  ```

  Confirm every constructor call supplies branch depth, the fallback path
  increases it sequentially, side-branch entry resets it to zero, and global
  depth checks still reference `Depth`.

### Task 2: Add weighted budget spawning and batch tracking

**Files:**
- Modify: `Scripts/Enemies/EnemySpawner.cs`
- Inspect: `Scripts/Enemies/EnemyProfile.cs`, `Scripts/Enemies/EnemyProfiles.cs`, `Prefabs/EnemyProfiles.asset`

**Interfaces:**
- Consumes: the existing `EnemyProfiles.profiles` list and each profile's `prefab`, `weight`, `difficultyScore`, and `maxSpawnedPerRoom`.
- Produces: `public bool SpawnBudgetedForRoom(Vector2Int roomPosition, int branchDepth, Action onEncounterCleared)`.
- Preserves: `public bool SpawnForRoom(Vector2Int roomPosition, Action onEnemyDefeated)` for the current single-profile boss-room path.

- [ ] **Step 1: Add the budget curve and batch runtime state.**

  Add a serialized `AnimationCurve roomBudgetByBranchDepth`. Treat its output
  as budget points and clamp the evaluated budget to zero or greater. Replace
  the singular tracked-object state with a list of spawned `GameObject`
  instances, the active room position, one completion callback, and a flag
  preventing duplicate completion. Keep `profileIndexToSpawn` for the existing
  single-profile boss-room path.

  Validate the weighted profile pool independently of `profileIndexToSpawn` so
  an invalid single-profile index cannot disable regular-room spawning.

- [ ] **Step 2: Implement weighted candidate selection.**

  Add a helper with this contract:

  ```csharp
  private bool TryChooseProfile(
      float remainingBudget,
      int[] roomSpawnCounts,
      out int profileIndex)
  ```

  Build the candidate set from profiles with an assigned prefab, positive
  weight, positive `difficultyScore`, remaining room cap, and cost no greater
  than `remainingBudget`. Sum only candidate weights. If the sum is zero,
  return `false`. Otherwise draw `UnityEngine.Random.value * totalWeight` and
  select the candidate whose cumulative weight contains the draw. Repeated
  calls may select the same profile until its cap is reached.

- [ ] **Step 3: Fill the room budget only with successful placements.**

  Implement `SpawnBudgetedForRoom` as follows:

  1. Evaluate `roomBudgetByBranchDepth` with `branchDepth`; return `false` for
     an empty curve or non-positive budget.
  2. Create a per-profile room-count array and repeatedly call
     `TryChooseProfile` while a candidate fits.
  3. Choose a room spawn marker using the existing `spawnPoints`/`Spawns`
     lookup, cast down from its configured height, and try another marker if
     the ray misses. Keep the existing transform fallback when no markers exist.
  4. If no marker produces a ground hit, stop selection without spending the
     selected profile's cost or cap.
  5. Instantiate the profile prefab at the hit point. Only after a successful
     instantiate, increment that profile's count and subtract
     `difficultyScore` from the remaining budget.
  6. Return `false` if the batch contains no instances; otherwise store its
     tracked instances and callback, then return `true`.

  Reuse valid markers when the budget produces more enemies than available
  markers. If the curve is missing, all profiles are ineligible, or placement
  fails before the first enemy, let `RoomNavigator` clear the room immediately.

- [ ] **Step 4: Complete the encounter after all spawned objects are destroyed.**

  Update the existing `Update()` tracking path to handle a list. Keep the
  encounter active while any tracked Unity object is non-null. Once none
  remain, clear tracking state before invoking the saved callback, and invoke
  it at most once. This intentionally waits for each enemy's existing delayed
  `Destroy`/death cleanup; do not edit `EnemyHealthScript` or concrete enemy
  scripts outside the writable project directory.

  Reuse this tracking path for the existing single-profile `SpawnForRoom`
  method so boss-room completion continues to clear its room.

- [ ] **Step 5: Inspect selection and completion guards.**

  Run:

  ```bash
  rtk rg -n "SpawnBudgetedForRoom|TryChooseProfile|difficultyScore|maxSpawnedPerRoom|roomBudgetByBranchDepth|trackedEnemies|onEncounterCleared" Scripts/Enemies/EnemySpawner.cs
  rtk git diff --check
  ```

  Confirm no candidate can be selected with zero total weight, the cap and
  cost are checked before every pick, failed ground placement does not spend
  budget, and completion cannot call the callback twice.

### Task 3: Route regular rooms through the budgeted spawner

**Files:**
- Modify: `Scripts/Rooms/RoomNavigator.cs`
- Inspect: `Scripts/Rooms/RoomDoorTrigger.cs`, `Scripts/Rooms/Room.cs`

**Interfaces:**
- Consumes: `GeneratedRoomData.BranchDepth`, the existing
  `EnemySpawner.SpawnForRoom`, and the new
  `EnemySpawner.SpawnBudgetedForRoom`.
- Preserves: `RoomNavigator.ClearRoom(GeneratedRoomData)` as the point that
  marks a room cleared and opens its connected doors.

- [ ] **Step 1: Keep the existing locked-door entry behavior.**

  Preserve `ApplyRoom`'s early return for an already-cleared room and preserve
  its call to `visibleRoom.SetDoorState(..., room.IsLocked)`. `RoomDoorTrigger`
  already refuses navigation unless the selected connected-door bit is
  unlocked.

- [ ] **Step 2: Use budget spawning for regular rooms and retain boss behavior.**

  For a locked room marked `IsBossRoom`, continue calling the existing
  single-profile `SpawnForRoom`. For other locked rooms, call:

  ```csharp
  enemySpawner.SpawnBudgetedForRoom(
      room.GridPosition,
      room.BranchDepth,
      () => ClearRoom(room));
  ```

  If no spawner exists or the chosen method returns `false`, call
  `ClearRoom(room)` so invalid data cannot leave the doors locked. Do not
  unlock a regular room while any spawned instance remains.

- [ ] **Step 3: Inspect room-clear and boss paths.**

  Run:

  ```bash
  rtk rg -n "ApplyRoom|SpawnForRoom|SpawnBudgetedForRoom|ClearRoom|IsBossRoom|SetDoorState" Scripts/Rooms/RoomNavigator.cs
  rtk rg -n "UnlockedDoors|TryNavigate" Scripts/Rooms/RoomDoorTrigger.cs
  rtk git diff --check
  ```

  Confirm regular encounters receive `BranchDepth`, boss rooms keep their
  current single-profile spawn behavior, and `ClearRoom` only unlocks doors
  for the currently visible logical room.

### Task 4: Review scene wiring and finish static validation

**Files:**
- Inspect: `RoomGen.unity`, `Prefabs/EnemyProfiles.asset`
- Do not modify profile tuning numbers in this task.

- [ ] **Step 1: Confirm existing scene references remain valid.**

  Check that `RoomGen.unity` still references the single `EnemyProfiles` asset,
  keeps `profileIndexToSpawn` for the boss-room path, and retains the current
  spawn-point, ground-height, ground-distance, and layer-mask settings. Confirm
  `Prefabs/EnemyProfiles.asset` contains exactly one profile each for CatBot,
  Shooterbot, Turret, Drone, Drone2, and Spider.

  The current profile weights, costs, and caps are zero. Leave them unchanged;
  with those values, regular rooms should safely spawn nothing and unlock.
  Designer tuning is required before a gameplay spawn pass.

- [ ] **Step 2: Run final static checks.**

  Run:

  ```bash
  rtk rg -n "new GeneratedRoomData|BranchDepth|SpawnBudgetedForRoom|SpawnForRoom|IsBossRoom|roomBudgetByBranchDepth" Scripts/Rooms Scripts/Enemies RoomGen.unity
  rtk git diff --check
  rtk git status --short
  ```

  No automated tests are added or run. Unity Play Mode validation can be done
  when explicitly requested, after nonzero profile and curve values are set.
  Do not commit without the user's explicit approval.
