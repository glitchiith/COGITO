# Room Transition Navigation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Navigate between generated room-graph nodes by pressing `I` near a connected door, while reconfiguring one visible room object behind a black fade.

**Architecture:** `RoomNavigator` owns current grid position, nearby-door interaction, fade state, and player repositioning. `RoomGenerator.GeneratedMap` remains the graph source; `Room.SetDoors` updates the existing visible room's active doors and blocks. The player input asset gains an `Interact` action bound to `I`.

**Tech Stack:** Unity C#, Unity Input System, Unity UI (`CanvasGroup`/`Image`), coroutine-based transitions.

## Global Constraints

- `RoomGenerator` remains an in-memory `GeneratedMap` generator and does not instantiate room prefabs.
- Navigation keeps one visible room object and changes only its runtime door configuration.
- The visible room's existing door and door-block references are authoritative for display; `RoomCollider` is not used as room geometry.
- Modify only files under `Assets/ProjectWork/Nikil` and keep Unity `.meta` files beside new assets.
- Do not add or run tests; Unity Editor play-mode verification is unavailable in this environment.

---

### Task 1: Add runtime door-mask configuration to `Room`

**Files:**
- Modify: `Scripts/Room.cs` near the existing Door Calculations methods.

**Interfaces:**
- Produces `public void SetDoors(RoomDoors doors)`, which stores the runtime mask and reapplies existing active-door and door-block state.

- [ ] **Step 1: Add the setter method**

Insert immediately after `GetDoors()`:

```csharp
public void SetDoors(RoomDoors doors)
{
    roomDoors = doors;
    ApplyDoorConfiguration();
}
```

- [ ] **Step 2: Verify the method is in the existing door region**

Run:

```bash
rtk rg -n "GetDoors|SetDoors|ApplyDoorConfiguration" Scripts/Room.cs
```

Expected: all three methods appear in the Door Calculations section, with `SetDoors` calling `ApplyDoorConfiguration`.

---

### Task 2: Add the `I` interaction action

**Files:**
- Modify: `Player/PlayerInput.inputactions` in the `PlayerMove` map.

**Interfaces:**
- Produces an action named `Interact` with a keyboard binding at `<Keyboard>/i`.

- [ ] **Step 1: Add the action definition**

Add this button action to the map's `actions` array:

```json
{
    "name": "Interact",
    "type": "Button",
    "id": "b8cf44ae-5d33-4e0b-ae9f-3f9c1f5f0e2d",
    "expectedControlType": "",
    "processors": "",
    "interactions": "",
    "initialStateCheck": false
}
```

- [ ] **Step 2: Add the keyboard binding**

Add this binding to the map's `bindings` array:

```json
{
    "name": "",
    "id": "dcfbb4f0-d75d-4c8a-86a4-e8ce6d04a6ed",
    "path": "<Keyboard>/i",
    "interactions": "",
    "processors": "",
    "groups": "",
    "action": "Interact",
    "isComposite": false,
    "isPartOfComposite": false
}
```

- [ ] **Step 3: Verify the JSON action and binding**

Run:

```bash
rtk rg -n '"name": "Interact"|<Keyboard>/i' Player/PlayerInput.inputactions
```

Expected: one action definition and one binding are present.

---

### Task 3: Implement `RoomNavigator`

**Files:**
- Create: `Scripts/RoomNavigator.cs`
- Create: `Scripts/RoomNavigator.cs.meta`

**Interfaces:**
- Consumes `RoomGenerator.GeneratedMap`, `RoomGenerator.GetGridOffset`, `Room.SetDoors`, and the player's `PlayerInput` action named `Interact`.
- Produces a scene component with serialized references for `RoomGenerator`, visible `Room`, player, interaction radius, spawn offset, fade duration, and canvas sorting order.

- [ ] **Step 1: Add component configuration and runtime state**

Implement `RoomNavigator : MonoBehaviour` with:

```csharp
[SerializeField] private RoomGenerator roomGenerator;
[SerializeField] private Room visibleRoom;
[SerializeField] private Transform player;
[SerializeField, Min(0.1f)] private float interactionRadius = 3f;
[SerializeField, Min(0.1f)] private float spawnOffset = 2f;
[SerializeField, Min(0.01f)] private float fadeDuration = 0.35f;
[SerializeField] private int fadeSortingOrder = 1000;
```

Cache `PlayerInput`, `NikilPlayerController`, `InputAction interactAction`, `CanvasGroup fadeGroup`, the current `Vector2Int`, and a transition guard. Discover missing generator/room/player references at startup with `FindObjectOfType`/`GameObject.FindGameObjectWithTag("Player")`; log one error and disable the component if required references or the action are missing.

- [ ] **Step 2: Initialize the start node and fade overlay**

In `Start`, wait until `roomGenerator.GeneratedRoomCount > 0`; otherwise return until `Update` sees the generated map. Once available, retrieve `Vector2Int.zero`, call `visibleRoom.SetDoors(startData.Doors)`, create a `ScreenSpaceOverlay` canvas with a black `Image` and `CanvasGroup`, and cache `interactAction = playerInput.actions.FindAction("Interact", false)`.

- [ ] **Step 3: Resolve nearby connected doors**

For each of `RoomDoors.North`, `South`, `East`, and `West`, require:

```csharp
(currentData.ConnectedDoors & door) != 0
visibleRoom.HasDoors(door)
roomGenerator.TryGetRoom(currentGridPosition + roomGenerator.GetGridOffset(door), out destination)
```

Use the visible room's matching public door transform to measure player distance. Select the closest valid door within `interactionRadius` when `interactAction.WasPressedThisFrame()` is true.

- [ ] **Step 4: Implement the guarded fade-and-swap coroutine**

The coroutine must:

1. Set the transition guard and disable `NikilPlayerController`.
2. Interpolate the fade group's alpha from 0 to 1 over `fadeDuration`.
3. Set `currentGridPosition` to the destination position and call `visibleRoom.SetDoors(destination.Doors)`.
4. Find the destination's opposite door transform; place the player at that door plus an inward vector toward `visibleRoom.transform.position`, scaled by `spawnOffset`, and rotate the player toward the room center. If the reference is missing, place at the room center.
5. Interpolate alpha from 1 to 0, re-enable movement, and clear the guard.

- [ ] **Step 5: Verify the navigator's static flow**

Run:

```bash
rtk rg -n "class RoomNavigator|Interact|ConnectedDoors|SetDoors|StartTransition|fadeDuration|spawnOffset" Scripts/RoomNavigator.cs
```

Expected: the script contains the required graph lookup, action lookup, fade coroutine, room reconfiguration, and spawn placement paths.

---

### Task 4: Wire the navigator into `RoomGen.unity`

**Files:**
- Modify: `RoomGen.unity` on the existing `RoomGenerator` GameObject.

**Interfaces:**
- Consumes the `RoomNavigator` component from Task 3.
- Produces a scene that runs navigation with the existing visible room and Player prefab; no room prefab is added.

- [ ] **Step 1: Add the component to the existing GameObject**

Add the new script component to the `RoomGenerator` GameObject and serialize the visible room reference, player reference, and defaults:

```yaml
  roomGenerator: {fileID: 77377917}
  visibleRoom: {fileID: 521776820}
  player: {fileID: 543450653270535800}
  interactionRadius: 3
  spawnOffset: 2
  fadeDuration: 0.35
  fadeSortingOrder: 1000
```

Use the existing scene object file IDs, not a duplicated room or player.

- [ ] **Step 2: Verify scene references and no prefab instantiation**

Run:

```bash
rtk rg -n "Assembly-CSharp::RoomNavigator|visibleRoom:|player:|roomGenerator:" RoomGen.unity
```

Expected: exactly one navigator component is attached to the existing generator object and its references point to the existing scene room/player.

---

### Task 5: Final static verification

**Files:**
- Inspect: `Scripts/Room.cs`, `Scripts/RoomNavigator.cs`, `Player/PlayerInput.inputactions`, `RoomGen.unity`.

- [ ] **Step 1: Check whitespace and targeted symbols**

Run:

```bash
rtk git diff --check -- Assets/ProjectWork/Nikil/Scripts/Room.cs Assets/ProjectWork/Nikil/Scripts/RoomNavigator.cs Assets/ProjectWork/Nikil/Player/PlayerInput.inputactions Assets/ProjectWork/Nikil/RoomGen.unity
rtk rg -n "SetDoors|RoomNavigator|Interact|fadeDuration|ConnectedDoors|spawnOffset" Assets/ProjectWork/Nikil/Scripts Assets/ProjectWork/Nikil/Player/PlayerInput.inputactions Assets/ProjectWork/Nikil/RoomGen.unity
```

Expected: no diff-check output and all required symbols are found.

- [ ] **Step 2: Report Unity limitation**

Do not run tests or add a test project. Report that Unity Editor play-mode verification remains required to confirm the physical door trigger distance, fade rendering, and player spawn placement.
