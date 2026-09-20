# Enemy Layer Redesign Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the unconditional room enemy reset with a depth-scaled, single-batch encounter that locks doors until defeat and persists cleared logical rooms.

**Architecture:** `RoomGenerator` remains the source of structural depth. `RoomNavigator` passes only a room grid position and depth to `EnemySpawner`, applies locked or unlocked door masks, and consumes an encounter-cleared event. `EnemySpawner` owns cleared-room state, count-based difficulty balancing, enemy tracking, and defeat notifications.

**Tech Stack:** Unity C#, `MonoBehaviour`, `AnimationCurve`, Unity scene YAML, existing `EnemyHealthScript` and `IEnemyHealth` components.

## Global Constraints

- Use `GeneratedRoomData.Depth`, never room visitation order, for difficulty.
- Version one has one enemy batch per room and no waves.
- Difficulty increases only through enemy count; enemy scores only balance the batch composition.
- Keep boss-room and shop behavior untouched.
- Preserve existing enemy prefab types; replace only the temporary `TempEnemy` scene assignment with existing regular enemy prefabs.
- Preserve Unity `.meta` files and restrict all edits to `Assets/ProjectWork/Nikil`.
- Do not add tests unless explicitly requested; validate with code inspection and Unity Editor workflow.
- Do not commit any changes without explicit user approval.

## File Map

- Create `Chakradhari/Scripts/Enemy/IEnemyDefeatNotifier.cs`: optional one-shot defeat event contract.
- Modify `Chakradhari/Scripts/Enemy/EnemyHealthScript.cs`: emit the defeat event once before invoking the existing enemy death behavior.
- Modify `Scripts/Enemies/EnemySpawner.cs`: own room state, count curve, difficulty-budgeted selection, active-enemy tracking, and encounter completion.
- Modify `Scripts/Rooms/RoomNavigator.cs`: pass structural room data to the spawner, lock doors during active encounters, and unlock after completion.
- Modify `RoomGen.unity`: configure regular enemy options, weights, scores, count curve, and budget.
- Create `.meta` only for the new `IEnemyDefeatNotifier.cs`; preserve all existing metadata.
- Keep `Prefabs/TempEnemy.prefab` untouched and unreferenced by `RoomGen.unity`.

---

### Task 1: Add the optional enemy defeat notification

**Files:**
- Create: `Chakradhari/Scripts/Enemy/IEnemyDefeatNotifier.cs`
- Create: `Chakradhari/Scripts/Enemy/IEnemyDefeatNotifier.cs.meta`
- Modify: `Chakradhari/Scripts/Enemy/EnemyHealthScript.cs:6-33`

**Interfaces:**
- Produces `Nikil.Chakradhari.IEnemyDefeatNotifier` with `event System.Action Defeated`.
- `EnemyHealthScript` implements the interface without changing `IEnemyHealth`, concrete enemy death methods, or boss logic.

- [ ] **Step 1: Create the event interface.**

  Add this exact file:

  ```csharp
  namespace Nikil.Chakradhari
  {
  using System;

  public interface IEnemyDefeatNotifier
  {
      event Action Defeated;
  }
  }
  ```

  Create its Unity script metadata beside it with a new GUID and the standard
  `MonoImporter` fields used by the neighboring C# `.meta` files.

- [ ] **Step 2: Make `EnemyHealthScript` emit one notification.**

  Add `using System;`, implement `IEnemyDefeatNotifier`, add:

  ```csharp
  private bool hasDefeated;
  public event Action Defeated;
  ```

  Change lethal handling in `TakeDamage` to use `currentHealth <= 0f` and guard
  it with `!hasDefeated`:

  ```csharp
  if (currentHealth <= 0f && !hasDefeated)
  {
      hasDefeated = true;
      Defeated?.Invoke();
      eh.Die();
  }
  ```

  Keep the existing health-display update and existing `IEnemyHealth.Die()`
  call order after the notification. Do not edit any boss or concrete enemy
  script.

- [ ] **Step 3: Inspect the notification surface.**

  Run:

  ```bash
  rtk rg -n "IEnemyDefeatNotifier|Defeated|currentHealth <=|IEnemyHealth" Chakradhari/Scripts/Enemy Chakradhari/Scripts/Enemies
  rtk git diff --check
  ```

  Expected: the new interface is implemented only by `EnemyHealthScript`, and
  the existing `IEnemyHealth` contract remains unchanged.

---

### Task 2: Replace fixed reset spawning with a count-based encounter

**Files:**
- Modify: `Scripts/Enemies/EnemySpawner.cs`

**Interfaces:**
- Consumes `Nikil.Chakradhari.IEnemyDefeatNotifier` when a spawned prefab has one.
- Produces `public event System.Action<Vector2Int> EncounterCleared`.
- Produces `public bool IsRoomCleared(Vector2Int roomPosition)`.
- Produces `public bool EnterRoom(Vector2Int roomPosition, int structuralDepth)`.

- [ ] **Step 1: Replace spawn-option and runtime state definitions.**

  Add `using System;` and `using Nikil.Chakradhari;`. Extend the serialized
  option with:

  ```csharp
  [Min(0f)] public float difficultyScore = 1f;
  ```

  Replace `allowMultipleSpawns` with:

  ```csharp
  [SerializeField] private AnimationCurve enemyCountByDepth = new AnimationCurve(
      new Keyframe(0f, 1f),
      new Keyframe(1f, 2f),
      new Keyframe(2f, 3f),
      new Keyframe(4f, 4f),
      new Keyframe(8f, 5f));
  [SerializeField, Min(0f)] private float difficultyBudgetPerEnemy = 2f;
  ```

  Add runtime state for `HashSet<Vector2Int> clearedRooms`, the active room,
  the tracked enemy records, and a cleanup guard. Each tracked record stores
  the instance, optional `IEnemyDefeatNotifier`, and the exact `Action`
  delegate subscribed to that notifier so it can be unsubscribed safely.

- [ ] **Step 2: Implement the room-entry contract.**

  Implement:

  ```csharp
  public event Action<Vector2Int> EncounterCleared;

  public bool IsRoomCleared(Vector2Int roomPosition)
  {
      return clearedRooms.Contains(roomPosition);
  }

  public bool EnterRoom(Vector2Int roomPosition, int structuralDepth)
  {
      ClearActiveEnemies();
      activeRoomPosition = roomPosition;
      hasActiveRoom = true;

      if (clearedRooms.Contains(roomPosition))
          return true;

      int enemyCount = EvaluateEnemyCount(structuralDepth);
      if (!TrySpawnEncounter(enemyCount))
      {
          hasActiveRoom = false;
          Debug.LogError("EnemySpawner could not start the room encounter; doors will remain usable.", this);
          return false;
      }

      return true;
  }
  ```

  `ClearActiveEnemies` must first unsubscribe defeat delegates, set the cleanup
  guard, destroy only tracked instances, clear the tracked list, and then reset
  the guard. It must never add the active room to `clearedRooms`.

- [ ] **Step 3: Implement depth-curve evaluation.**

  Add `EvaluateEnemyCount(int structuralDepth)`. If the curve is null or has no
  keys, log an error and return `0` so `EnterRoom` fails safely. Otherwise clamp
  the curve input between the first and last key times, evaluate it, round with
  `Mathf.RoundToInt`, and clamp the result to a minimum of `1`.

- [ ] **Step 4: Implement difficulty-budgeted weighted selection.**

  `TrySpawnEncounter(int enemyCount)` must validate enemy options and spawn
  points, then select exactly `enemyCount` options before instantiating them.
  The total budget is `enemyCount * difficultyBudgetPerEnemy`.

  For each selection slot:

  1. Calculate the minimum non-negative difficulty score among valid options.
  2. Calculate the highest score that still leaves the minimum score for every
     remaining slot.
  3. Build candidates whose score is no higher than that limit.
  4. Select from candidates using their positive weights.
  5. Subtract the selected score from the remaining budget.

  If the configured budget is below the minimum possible total score, use the
  lowest-score option for every slot and log one warning. This guarantees the
  requested count without allowing an impossible configuration to deadlock the
  encounter algorithm. Ignore null options, null prefabs, non-positive weights,
  and negative scores during selection.

  Use spawn points cyclically (`index % spawns.childCount`) so counts larger
  than the available point count remain supported. Preserve the existing
  downward ground raycast and spawn-height behavior.

- [ ] **Step 5: Track defeat notifications and destruction fallback.**

  After instantiating each enemy, search its hierarchy for a component that
  implements `IEnemyDefeatNotifier`. If present, subscribe a delegate that
  calls `HandleEnemyDefeated(trackedEnemy)`. If absent, retain the tracked
  instance and let `Update()` detect Unity's destroyed-object null state.

  `HandleEnemyDefeated` must ignore cleanup callbacks, remove the record once,
  unsubscribe its delegate, and call `CompleteEncounterIfEmpty()`.

  `CompleteEncounterIfEmpty()` must do nothing while cleanup is active or while
  the tracked list is non-empty. Otherwise it adds `activeRoomPosition` to
  `clearedRooms`, sets the active encounter state complete, and invokes:

  ```csharp
  EncounterCleared?.Invoke(activeRoomPosition);
  ```

  The event must fire once per logical room. `OnDisable()` must clean active
  objects and subscriptions without clearing the persistent room set.

- [ ] **Step 6: Inspect spawner behavior statically.**

  Run:

  ```bash
  rtk rg -n "ResetForRoom|EnterRoom|IsRoomCleared|EncounterCleared|enemyCountByDepth|difficultyScore|difficultyBudgetPerEnemy|Update\(|ClearActiveEnemies" Scripts/Enemies/EnemySpawner.cs
  rtk git diff --check
  ```

  Expected: no unconditional reset API remains, no wave fields exist, and the
  spawner has one count-based encounter path.

---

### Task 3: Lock and unlock room doors through `RoomNavigator`

**Files:**
- Modify: `Scripts/Rooms/RoomNavigator.cs`

**Interfaces:**
- Consumes `EnemySpawner.IsRoomCleared`, `EnemySpawner.EnterRoom`, and
  `EnemySpawner.EncounterCleared`.
- Continues to use `Room.SetDoorState(RoomDoors, RoomDoors)` as the sole visible
  room door-state application method.

- [ ] **Step 1: Subscribe to encounter completion safely.**

  Subscribe after `enemySpawner` discovery, unsubscribe in `OnDisable`,
  re-subscribe in `OnEnable`, and unsubscribe again in `OnDestroy` as an
  additional cleanup guard so the navigator cannot retain a stale event
  handler.

- [ ] **Step 2: Replace `ResetForRoom()` in `ApplyRoom`.**

  Apply the visible room's present doors with `RoomDoors.None` while an
  uncleared encounter is active. Call:

  ```csharp
  bool encounterStarted = enemySpawner == null
      || enemySpawner.EnterRoom(room.GridPosition, room.Depth);
  bool roomWasCleared = enemySpawner == null
      || enemySpawner.IsRoomCleared(room.GridPosition);
  RoomDoors unlockedDoors = !encounterStarted || roomWasCleared
      ? room.ConnectedDoors
      : RoomDoors.None;

  visibleRoom.SetDoorState(room.Doors, unlockedDoors);
  ```

  If `EnterRoom` returns `false`, apply `room.ConnectedDoors` so a bad enemy
  configuration fails open instead of trapping the player. Keep
  `currentGridPosition` and `IsInitialized` behavior unchanged.

- [ ] **Step 3: Unlock only the currently visible room after completion.**

  Add a callback receiving `Vector2Int roomPosition`. Return immediately if it
  is not `currentGridPosition`. Otherwise retrieve the current
  `GeneratedRoomData` through `roomGenerator.TryGetRoom` and call:

  ```csharp
  visibleRoom.SetDoorState(currentRoom.Doors, currentRoom.ConnectedDoors);
  ```

  Do not change `RoomDoorTrigger`; it already checks `Room.UnlockedDoors`.

- [ ] **Step 4: Inspect navigation integration.**

  Run:

  ```bash
  rtk rg -n "ResetForRoom|EnterRoom|IsRoomCleared|EncounterCleared|SetDoorState" Scripts/Rooms/RoomNavigator.cs Scripts/Rooms/RoomDoorTrigger.cs
  rtk git diff --check
  ```

  Expected: `RoomNavigator` is the only room-layer consumer of the enemy
  encounter event, and no door trigger bypasses `UnlockedDoors`.

---

### Task 4: Configure the scene with existing killable enemy prefabs

**Files:**
- Modify: `RoomGen.unity`
- Inspect only: `Chakradhari/Prefab/cat_robot.prefab`, `Chakradhari/Prefab/Turret.prefab`, and their `.meta` files

**Interfaces:**
- Serializes the fields created by Tasks 2 and 3 without changing prefab
  assets.

- [ ] **Step 1: Replace the temporary enemy option.**

  Replace the current `TempEnemy` option in the `EnemySpawner` component with:

  ```yaml
  enemyOptions:
  - prefab: {fileID: 956630782465318190, guid: 5bc9658ae6cbe0cdaacfe37d5344027e, type: 3}
    weight: 1
    difficultyScore: 2
  - prefab: {fileID: 2315641353440118232, guid: 679ee655b284e21d3afd7826d9e913a7, type: 3}
    weight: 1
    difficultyScore: 1
  ```

  Keep the existing `spawns`, raycast, layer-mask, and height values. Remove
  the obsolete `allowMultipleSpawns` serialized field.

- [ ] **Step 2: Serialize the V1 count and budget configuration.**

  Add `enemyCountByDepth` using the same curve YAML format already present in
  `RoomGen.unity`, with endpoint values matching the code defaults: depth `0`
  maps to count `1`, depth `1` to `2`, depth `2` to `3`, depth `4` to `4`, and
  depth `8` to `5`. Set `difficultyBudgetPerEnemy: 2`.

- [ ] **Step 3: Verify serialized references.**

  Run:

  ```bash
  rtk rg -n "TempEnemy|enemyOptions:|difficultyScore|enemyCountByDepth|difficultyBudgetPerEnemy|allowMultipleSpawns|5bc9658ae6cbe0cdaacfe37d5344027e|679ee655b284e21d3afd7826d9e913a7" RoomGen.unity
  rtk git diff --check
  ```

  Expected: no `TempEnemy` reference or `allowMultipleSpawns` field remains in
  the scene, both regular prefab GUIDs are present, and no `.meta` file is
  removed.

---

### Task 5: Verify the complete room encounter workflow

**Files:**
- Inspect: `Scripts/Rooms/RoomGenerator.cs`, `Scripts/Rooms/RoomNavigator.cs`,
  `Scripts/Rooms/Room.cs`, `Scripts/Rooms/RoomDoorTrigger.cs`,
  `Scripts/Enemies/EnemySpawner.cs`, `RoomGen.unity`
- Do not create test files.

- [ ] **Step 1: Run final static scans.**

  Run:

  ```bash
  rtk rg -n "wave|ResetForRoom|TempEnemy|EnemySpawner|GeneratedRoomData|Depth|EncounterCleared|IsRoomCleared|SetDoorState" Scripts RoomGen.unity
  rtk git diff --check
  rtk git status --short
  ```

  Confirm that `Depth` is passed from generated room data, no wave behavior was
  added, and only the intended files are changed.

- [ ] **Step 2: Validate in Unity Editor Play Mode when available.**

  Open the parent Unity project and `RoomGen.unity`. Confirm:

  1. The starting room generates and spawns the count for depth `0`.
  2. Connected doors remain blocked while regular enemies are alive.
  3. Defeating all spawned enemies unlocks connected doors once.
  4. A later visit to the cleared room creates no new enemies.
  5. Rooms with different structural depths use the count curve, regardless of
     generation traversal order.
  6. Cat and turret instances use their existing behavior and defeat cleanup.
  7. Boss and shop assets remain unaffected.

- [ ] **Step 3: Report validation without committing.**

  Summarize static checks and Unity Editor checks performed. Leave all changes
  uncommitted until the user explicitly approves a commit.
