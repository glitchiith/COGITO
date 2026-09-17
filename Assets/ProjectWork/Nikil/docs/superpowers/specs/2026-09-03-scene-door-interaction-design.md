# Scene Door Interaction Design

## Goal

Provide physical, scene-authored door interaction zones. When the player enters
a valid connected-door trigger, a scene-authored `Interact [I]` prompt appears;
pressing `I` uses the existing room navigation transition.

## Scope

- Add four trigger GameObjects to `RoomGen.unity`, one for North, South, East,
  and West, parented under the existing `RoomGenerator` object.
- Give each trigger a scene-owned `BoxCollider` with `isTrigger` enabled and a
  `RoomDoorTrigger` component containing its `RoomDoors` direction.
- Add a scene-owned screen-space Canvas prompt with a `CanvasGroup` and UI Text
  reading `Interact [I]`, initially hidden.
- Update `RoomNavigator` to discover the scene triggers, track which trigger
  the Player is inside, and show the prompt only when that door is connected in
  the current generated graph.
- Remove distance-based interaction as the source of truth; the trigger volume
  is the interaction boundary.
- Do not modify room prefab assets, instantiate trigger/UI objects at runtime,
  or add a second visible room.

## Architecture and Data Flow

`RoomDoorTrigger` is a small scene component with one serialized `RoomDoors`
value. `OnTriggerEnter` and `OnTriggerExit` call public methods on the
`RoomNavigator` found on the parent `RoomGenerator` object, only for the
Player-tagged collider.

`RoomNavigator` discovers all four scene triggers in `Awake`. It keeps a set of
entered directions. A direction is prompt-eligible only if the current
`GeneratedRoomData.ConnectedDoors` contains it, the visible `Room` currently
has that door active, and the graph contains the neighboring node. The prompt
CanvasGroup is visible while at least one eligible trigger is occupied, and
the nearest eligible door is selected when `Interact.WasPressedThisFrame()` is
true.

The existing fade coroutine remains responsible for movement locking,
reconfiguring the single visible room via `Room.SetDoors`, and repositioning the
player at the destination's opposite door. The entered-trigger set is cleared
when a transition begins so the old room cannot retrigger after teleportation.

## Scene Objects

`RoomGen.unity` owns:

- `RoomDoorTrigger_North`, `RoomDoorTrigger_South`,
  `RoomDoorTrigger_East`, and `RoomDoorTrigger_West`, each with a configured
  box trigger sized around its existing door position;
- `RoomInteractionPromptCanvas` with a `CanvasGroup` and centered bottom text
  `Interact [I]`.

The prompt is serialized into `RoomNavigator.interactionPrompt`. No fallback
Canvas or trigger creation is allowed in runtime code; missing scene wiring is
reported and navigation remains disabled only when the existing required
generator/room/player/input references are missing.

## Error Handling

Trigger events from non-Player colliders are ignored. An unconnected,
terminated, inactive, missing, or invalid destination door never shows the
prompt and cannot start a transition. Destroying or disabling a trigger removes
its direction from the navigator's entered set.

## Verification

Run `git diff --check` and targeted searches for all four scene trigger
components, `isTrigger: 1`, the `Interact [I]` text, and the navigator's trigger
callbacks. Unity Editor play-mode verification must confirm the prompt appears
inside each trigger and that pressing `I` transitions only through connected
doors; no test project exists in this directory.
