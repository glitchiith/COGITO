# Room Transition Navigation Design

## Goal

Let the player move through the generated room graph by approaching an active
door and pressing `I`, while keeping one room object in the scene and masking
the change with a black fade transition.

## Scope

- Keep `RoomGenerator` as the in-memory source of generated room data.
- Keep the existing scene room object; do not instantiate or destroy room
  prefabs during navigation.
- Add a runtime navigator that tracks the current generated grid position,
  detects nearby connected doors, and applies the destination door mask to the
  visible `Room` component.
- Add an `Interact` action bound to the keyboard `I` key in the existing Input
  System asset.
- Add a runtime-created black `CanvasGroup` overlay with configurable fade
  duration.

## Architecture and Data Flow

`RoomNavigator` is attached to the existing `RoomGenerator` scene object and
references the visible `Room` and player when explicitly assigned, falling back
to scene lookup when they are not. At startup it waits for `RoomGenerator` to
produce `GeneratedMap`, selects `Vector2Int.zero`, and applies that node's
`Doors` mask to the visible room through `Room.SetDoors`.

Each update checks the active connected doors on the current node. If the
player is within the configurable interaction radius of a door and the
`Interact` action was pressed, the navigator resolves the neighboring node
using `RoomGenerator.GetGridOffset`. Unconnected, terminated, missing, or
inactive doors do nothing.

Navigation runs as one guarded coroutine:

1. Disable player movement and fade the overlay from transparent to opaque.
2. Set the current grid position to the destination and call
   `visibleRoom.SetDoors(destination.Doors)`.
3. Place the player just inside the destination's opposite door, facing the
   room center.
4. Fade back to transparent and re-enable movement.

The visible room's existing door references and door-block references remain
the only geometry controls. A missing reference is handled by falling back to
the visible room's center instead of throwing during navigation.

## Configuration

`RoomNavigator` exposes:

- visible room and player references;
- interaction radius;
- player spawn offset from the destination door;
- fade duration and canvas sorting order.

`Room.SetDoors(RoomDoors)` updates the serialized mask at runtime and calls the
existing door-state application logic so active doors and inactive door blocks
stay synchronized.

## Error Handling

If the generator, visible room, player, input action, or generated start node
cannot be found, the navigator logs one clear error and remains inactive.
If a nearby door has no connected destination, interaction is ignored. A
transition guard prevents repeated requests while a fade is running.

## Verification

Run `git diff --check` and targeted searches for the new action, navigator,
door-configuration call, and transition coroutine. Unity Editor play-mode
verification is required for final confirmation but is unavailable in this
environment; no test project exists in this directory.
