# Scene Door Interaction Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add scene-authored door trigger volumes and an `Interact [I]` prompt that drives the existing single-room graph navigation.

**Architecture:** Four scene-owned trigger GameObjects each carry a `RoomDoorTrigger` direction and a trigger `BoxCollider`. `RoomNavigator` discovers those components, tracks Player enter/exit state, filters directions through the generated graph, and toggles a serialized scene `CanvasGroup` prompt. It continues to reconfigure the existing visible room and never creates trigger or UI objects at runtime.

**Tech Stack:** Unity C#, Unity physics triggers, Unity Input System, Unity UI `CanvasGroup`/`Text`.

## Global Constraints

- Add four trigger GameObjects to `RoomGen.unity`, one for North, South, East, and West, parented under the existing `RoomGenerator` object.
- Each trigger uses a scene-owned `BoxCollider` with `isTrigger` enabled and a `RoomDoorTrigger` component containing its `RoomDoors` direction.
- Add a scene-owned screen-space Canvas prompt with a `CanvasGroup` and UI Text reading `Interact [I]`, initially hidden.
- Do not create triggers or UI objects at runtime, modify room prefab assets, instantiate room prefabs, or add a second visible room.
- `RoomGenerator` remains an in-memory graph source; `RoomCollider` is not used as visible room geometry.
- Modify only files under `Assets/ProjectWork/Nikil`, keep `.meta` files beside new assets, and do not add or run tests.

---

### Task 1: Add the scene door trigger component

**Files:**
- Create: `Scripts/RoomDoorTrigger.cs`
- Create: `Scripts/RoomDoorTrigger.cs.meta`

**Interfaces:**
- Consumes the scene's Player tag and parent `RoomNavigator`.
- Produces `public RoomDoors Door`, `OnTriggerEnter`, and `OnTriggerExit` callbacks that report occupancy to `RoomNavigator`.

- [ ] **Step 1: Implement `RoomDoorTrigger`**

Create the component with one serialized direction and parent lookup:

```csharp
using UnityEngine;

public sealed class RoomDoorTrigger : MonoBehaviour
{
    [SerializeField] private RoomDoors door;

    public RoomDoors Door => door;

    private RoomNavigator Navigator => GetComponentInParent<RoomNavigator>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Navigator?.SetDoorTriggerState(door, true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            Navigator?.SetDoorTriggerState(door, false);
    }
}
```

- [ ] **Step 2: Add the Unity metadata**

Create `Scripts/RoomDoorTrigger.cs.meta` with a unique GUID and a standard `MonoImporter` block, matching the existing script `.meta` format.

- [ ] **Step 3: Verify the trigger interface**

Run:

```bash
rtk rg -n "class RoomDoorTrigger|RoomDoors door|SetDoorTriggerState|OnTriggerEnter|OnTriggerExit" Scripts/RoomDoorTrigger.cs
```

Expected: the serialized direction, Player filtering, and both navigator callbacks are present.

---

### Task 2: Switch `RoomNavigator` to scene triggers and prompt state

**Files:**
- Modify: `Scripts/RoomNavigator.cs`.

**Interfaces:**
- Consumes `RoomDoorTrigger.SetDoorTriggerState` callbacks, `Room.SetDoors`, the generated graph, and the existing `Interact` action.
- Produces public `SetDoorTriggerState(RoomDoors door, bool isInside)` for scene trigger components.

- [ ] **Step 1: Add serialized prompt reference and trigger occupancy state**

Add `using System.Collections.Generic;`, then add these fields beside the existing serialized settings/runtime state:

```csharp
[SerializeField] private CanvasGroup interactionPrompt;
[SerializeField] private CanvasGroup fadeGroup;

private readonly HashSet<RoomDoors> enteredDoors = new HashSet<RoomDoors>();
private RoomDoorTrigger[] doorTriggers;
```

In `Awake`, discover scene-owned triggers with `GetComponentsInChildren<RoomDoorTrigger>(true)`. Do not instantiate fallback trigger or Canvas objects. If `interactionPrompt` is null, log a warning and keep navigation active without a prompt.

- [ ] **Step 2: Replace distance polling with trigger occupancy**

Add:

```csharp
public void SetDoorTriggerState(RoomDoors door, bool isInside)
{
    if (isInside)
        enteredDoors.Add(door);
    else
        enteredDoors.Remove(door);

    RefreshInteractionPrompt();
}
```

Replace the distance loop in `Update` with trigger-driven selection. Iterate `enteredDoors`, validate `ConnectedDoors`, `visibleRoom.HasDoors(door)`, destination lookup at `currentGridPosition + roomGenerator.GetGridOffset(door)`, and choose the closest valid door using its existing public transform. Start the existing transition coroutine for the chosen door.

- [ ] **Step 3: Add prompt validation and visibility**

Implement `RefreshInteractionPrompt()` and `TryGetDestination(...)` so the scene CanvasGroup alpha is `1f` only when at least one entered door is currently navigable, otherwise `0f`. Keep `blocksRaycasts` and `interactable` false. Hide the prompt before and during transitions; clear `enteredDoors` at transition start.

- [ ] **Step 4: Keep initialization and transition behavior intact**

`TryInitialize` must only call `visibleRoom.SetDoors(startData.Doors)` and use the serialized `interactionPrompt` and `fadeGroup`; remove `CreateFadeOverlay()` and its runtime Canvas/Image creation. The transition coroutine continues to animate the serialized scene fade CanvasGroup. Do not alter graph lookup, room swapping, or player repositioning semantics.

- [ ] **Step 5: Verify navigator trigger flow**

Run:

```bash
rtk rg -n "RoomDoorTrigger|SetDoorTriggerState|enteredDoors|RefreshInteractionPrompt|interactionPrompt|CreateFadeOverlay|StartTransition" Scripts/RoomNavigator.cs
```

Expected: trigger callbacks and prompt state are present, distance-only interaction is gone, and no runtime trigger creation remains.

---

### Task 3: Author trigger volumes and prompt UI in `RoomGen.unity`

**Files:**
- Modify: `RoomGen.unity`.

**Interfaces:**
- Consumes the `RoomDoorTrigger` and `RoomNavigator` components from Tasks 1–2.
- Produces four scene trigger objects and one scene prompt object, all serialized in the scene.

- [ ] **Step 1: Add four scene trigger GameObjects**

Add `RoomDoorTrigger_North`, `RoomDoorTrigger_South`, `RoomDoorTrigger_East`, and `RoomDoorTrigger_West` as children of the existing `RoomGenerator` transform (`77377918`). Each object must contain a `Transform`, `BoxCollider`, and `RoomDoorTrigger`; set `BoxCollider.m_IsTrigger: 1`, use a 3x3x3 trigger volume centered at the matching existing door position (`z=-10`, `z=10`, `x=10`, `x=-10`, y=1), and serialize direction values North `1`, South `2`, East `4`, West `8`.

- [ ] **Step 2: Add the scene prompt Canvas**

Add a child `RoomInteractionPromptCanvas` with `Canvas` (`ScreenSpaceOverlay`, sorting order `900`) and `CanvasGroup` alpha `0`, plus a centered-bottom child `Text` whose `m_Text` is `Interact [I]`, font size `32`, white color, and `raycastTarget: 0`. Use the built-in Arial font reference used by Unity UI Text (`fileID: 12800000`, zero GUID) so the scene object renders without a new asset. Add a child `RoomTransitionFadeCanvas` with `Canvas` (`ScreenSpaceOverlay`, sorting order `1000`), `CanvasGroup` alpha `0`, and a full-screen black `Image` child with `raycastTarget: 0`; serialize its CanvasGroup into `RoomNavigator.fadeGroup`.

- [ ] **Step 3: Serialize the references**

Add the four trigger components and both Canvas objects to the existing `RoomGenerator` object’s child list. Set the `RoomNavigator.interactionPrompt` and `RoomNavigator.fadeGroup` fields to the corresponding scene CanvasGroup file IDs. Do not add any `PrefabInstance` or modify files under `Rooms/`.

- [ ] **Step 4: Verify scene ownership**

Run:

```bash
rtk rg -n "RoomDoorTrigger_(North|South|East|West)|RoomInteractionPromptCanvas|RoomDoorTrigger|m_IsTrigger: 1|Interact \[I\]|interactionPrompt:" RoomGen.unity
```

Expected: four named scene triggers, four trigger components, one prompt Canvas, one prompt text, trigger colliders marked `isTrigger`, and one serialized prompt reference.

---

### Task 4: Final verification

**Files:**
- Inspect: `Scripts/Room.cs`, `Scripts/RoomDoorTrigger.cs`, `Scripts/RoomNavigator.cs`, `RoomGen.unity`, and their `.meta` files.

- [ ] **Step 1: Run static checks**

```bash
rtk git diff --check -- Assets/ProjectWork/Nikil/Scripts/Room.cs Assets/ProjectWork/Nikil/Scripts/RoomDoorTrigger.cs Assets/ProjectWork/Nikil/Scripts/RoomNavigator.cs Assets/ProjectWork/Nikil/RoomGen.unity
rtk rg -n "SetDoors|RoomDoorTrigger|SetDoorTriggerState|Interact \[I\]|m_IsTrigger: 1|interactionPrompt" Assets/ProjectWork/Nikil/Scripts Assets/ProjectWork/Nikil/RoomGen.unity
```

Expected: no whitespace errors and all required scene-trigger, prompt, and navigation symbols are present.

- [ ] **Step 2: Report Unity limitation**

Do not add or run tests. Report that Unity Editor play-mode verification is still required to confirm trigger enter/exit events, prompt visibility, and interaction at each physical door.
