# Generated Room Minimap Design

## Goal

Show the complete runtime-generated room topology as a permanent in-game minimap
while `RoomGen.unity` is running.

## Scope

The minimap is a topology view only. It does not instantiate room prefabs,
change generation rules, or replace the visible room presentation layer.

It will:

- show every entry in `RoomGenerator.GeneratedMap` immediately after generation;
- remain visible in the top-right corner of the screen;
- position markers from each room's `Vector2Int` grid coordinate;
- draw links for connected room doors;
- distinguish room types with simple colors;
- highlight the generated start room at `(0, 0)`.

## Architecture

Add a `RoomMinimap` MonoBehaviour under `Scripts/` and add it as a component to
the existing `RoomGenerator` GameObject in `RoomGen.unity`. The existing
`RoomGenerator` remains responsible for generation and continues to expose the
read-only `GeneratedMap`.

At runtime, `RoomMinimap` will create a screen-space overlay Canvas and a
top-right panel. It will build lightweight UI elements from the generated map:
room marker objects for rooms and line objects for connected doors. Since the
project has no minimap art assets, the component will create and reuse a
runtime 1x1 white sprite for these UI elements. No room prefab or gameplay
object is instantiated for minimap entries.

## Data flow

1. `RoomGenerator.Start` generates the map when `generateOnStart` is enabled.
2. `RoomMinimap` checks each frame until the generator has populated
   `GeneratedMap`, avoiding assumptions about `Start` call order.
3. It computes the minimum and maximum grid coordinates to determine a fitting
   scale and offset inside the panel.
4. It creates one marker per generated room and colors it from `RoomType`.
5. It creates one connector for each connected cardinal door. The target
   coordinate plus the opposite door is used as a pair key so the opposite
   side of the same connection cannot create a duplicate line.
6. The origin marker is highlighted as the current/start room. Dynamic player
   room tracking is intentionally deferred to the presentation layer.

## UI behavior

The panel is always visible, uses a fixed screen margin, and has a fixed
240-by-240 reference size with a `CanvasScaler` for screen independence. The
complete graph is fitted into the panel so negative and positive grid
coordinates are both supported. A capped cell size keeps small maps readable;
large maps scale down to remain inside the panel.

Room markers use a consistent square shape. Connectors are thin lines centered
between adjacent markers. Missing or terminated doors do not create links.

If generation is unavailable or produces no rooms, the panel remains empty and
does not throw. Rebuilding the minimap clears previously generated UI entries
before drawing the current map.

## Verification

No automated test framework exists in this directory, and `AGENT.md` forbids
adding or running tests unless explicitly requested. Verification will be
performed by opening `RoomGen.unity` in Unity and checking that:

- the minimap appears permanently in the top-right;
- its marker count matches `GeneratedRoomCount`;
- marker positions reflect the generated grid layout;
- connectors match connected room doors;
- the origin room is highlighted;
- generation and the visible room continue to work without console errors.
