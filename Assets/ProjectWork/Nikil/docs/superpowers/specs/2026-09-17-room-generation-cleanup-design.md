# Room Generation Cleanup Design

## Goal

Implement the cleanup roadmap from `docs/cleanup-review-2026-09-10.md` while
preserving the current visible-room navigation architecture. The scene will
continue to display one `Prefabs/room2.prefab` instance whose doors and player
position are updated from an in-memory generated map.

## Scope

### Generation data migration

- Introduce serializable plain room-layout data containing a door mask and
  spawn weight.
- Make `RoomGenerator` generate `GeneratedRoomData` from those layouts rather
  than from `Room` prefab components.
- Derive room type from the layout door mask and remove the prefab reference
  from generated nodes.
- Keep the generation algorithm and visible `room2.prefab` behavior unchanged.
- Replace editable cardinal offsets with fixed north/south/east/west offsets.
- After the scene data is migrated and references are rechecked, remove the
  legacy `Rooms/` layout prefabs, `Rooms/RoomLibrary.asset`,
  `Scripts/RoomLibrary.cs`, and `Blender/room.fbx` with their `.meta` files.
- Keep `Blender/room.blend`, `Prefabs/room2.prefab`, and its model
  dependencies.

### Navigation and lifecycle fixes

- Clear door-trigger occupancy, hold, and coroutine state in `OnDisable`.
- Retry a rejected navigation request only by starting a new hold while the
  player remains inside the same trigger.
- Apply visible-room present and connected door masks through one state update.
- Restore the prior `PlayerInput` and `NikilPlayerController` enabled states
  when a transition finishes or is interrupted.
- Make `FadeTransition` scene-owned, remove its cross-scene persistence, and
  retain only the parameterless API currently used by the scene.
- Give `EnemySpawner` an explicit logical-room reset: clear spawned enemies
  and respawn from the existing visible-room spawn points after a successful
  room application. No new room-specific enemy data is introduced.

### Minimap and editor cleanup

- Give `RoomMinimap` one explicit setup/cleanup lifecycle instead of separate
  `Awake`/`OnEnable` initialization paths.
- Build graph geometry and connections once per generated map; navigation only
  updates current/previous marker styling.
- Reuse one layout calculation for the runtime canvas and editor preview.
- Remove the inspector's collider-size and door-transform diagnostics because
  those values are not authoritative visible-room geometry.
- Stop mutating room objects on every inspector repaint; rely on actual edits
  and validation.
- Remove the custom `RoomDoorsDrawer` if the standard Unity flags field is
  sufficient.
- Remove confirmed unused copied player assets and `Blender/room.blend1`,
  always deleting each matching `.meta` file with its asset.

### Documentation and disposable artifacts

- Preserve the cleanup review and current implementation documentation.
- Archive superseded historical plans/specifications with an explicit index,
  rather than silently deleting project history.
- Remove `.code-review-graph` and `.superpowers/sdd` only after confirming
  they are generated review artifacts and are not active source.

## Data flow

```text
RoomLayout data
    -> RoomGenerator
    -> GeneratedRoomData map
    -> RoomNavigator
    -> visible room door masks, player position, enemy reset
    -> RoomMinimap current marker
```

The generator remains in-memory and does not instantiate layout prefabs.
`room2.prefab` remains the only visible room. Door masks remain the source of
room classification and compatibility checks; `RoomCollider` is not used as
visible-room geometry.

## Verification

1. Re-scan C# and Unity YAML references before and after generation-data
   migration and before each asset deletion.
2. Run available local C# or Unity project compilation checks; no new test
   framework is added.
3. Inspect the final diff for serialized-reference loss and confirm every
   deleted Unity asset has its `.meta` removed.
4. In Unity, validate generation, door transitions, rejected-door retry,
   transition interruption recovery, minimap updates, enemy reset, and the
   room inspector. If Unity is unavailable, document that Play Mode validation
   remains pending.

## Non-goals

- Replacing the single visible-room architecture.
- Adding room-specific enemy configuration or gameplay content.
- Rewiring the player to eliminate its existing dependency on the separate
  Chakradhari asset copies.
- Committing changes without explicit approval.
