# Enemy Layer Redesign Design

## Goal

Replace the current fixed one-pass enemy reset with a per-logical-room enemy
encounter. Version one uses a single enemy batch per room. It does not add
waves, boss behavior, shop behavior, or new enemy prefab types.

## Scope

- Spawn enemies the first time an uncleared generated room is entered.
- Derive the enemy count from structural `GeneratedRoomData.Depth` using an
  Inspector-configurable `AnimationCurve`.
- Lock every connected door while the room encounter is active.
- Unlock connected doors after every spawned enemy is defeated.
- Persist cleared state by logical room grid position so cleared rooms never
  respawn enemies on later visits.
- Configure each enemy option with a prefab, selection weight, and relative
  difficulty score.
- Remove the temporary `TempEnemy` scene assignment in favor of the existing
  killable regular enemy prefabs. The temporary asset itself is not deleted by
  this work.

## Non-goals

- No waves in version one. The previously considered wave-count curve and
  wave state are intentionally omitted.
- No boss-room changes.
- No shop or future content-layer changes.
- No door-lock redesign beyond locking connected room doors during the active
  encounter.
- No new enemy prefab type.

## Architecture

`RoomGenerator` remains the owner of the generated graph and its structural
depth. `RoomNavigator` remains the adapter between the room layer and the
enemy layer. `EnemySpawner` owns encounter state and does not query the
generator directly.

```text
RoomGenerator
    -> GeneratedRoomData { GridPosition, Depth, ConnectedDoors }
    -> RoomNavigator.EnterRoom
    -> EnemySpawner.EnterRoom(gridPosition, depth)
    -> EnemySpawner.EncounterCleared
    -> RoomNavigator unlocks ConnectedDoors
```

The spawner interface receives `Vector2Int` and `int` values rather than a
`GeneratedRoomData` reference, keeping the enemy layer independent of room
generation types.

## Encounter lifecycle

`EnemySpawner` stores cleared logical rooms in a `HashSet<Vector2Int>`.

When a room is entered:

1. If its position is already cleared, no enemies are spawned and the
   navigator applies the room's connected doors as unlocked.
2. Otherwise, the navigator applies the room with connected doors locked and
   the spawner evaluates the enemy-count curve using `Depth`.
3. The spawner creates one batch of that many enemies and tracks each
   instance.
4. When all tracked enemies report defeat or are destroyed, the spawner marks
   the grid position cleared and raises its encounter-cleared notification.
5. The navigator unlocks the room's connected doors.

Because doors are locked during an active encounter, the player cannot leave
an uncleared room through normal navigation. If a room is revisited after it
has been cleared, its stored state prevents respawning.

The encounter must fail safely if no valid enemy option or spawn point is
available: log an error and unlock the connected doors rather than leaving
the player permanently locked in a misconfigured room.

## Enemy count and difficulty balancing

The spawner exposes:

- `AnimationCurve enemyCountByDepth`
- Per-option `prefab`
- Per-option `weight`
- Per-option `difficultyScore`
- `difficultyBudgetPerEnemy`

The requested count is the rounded curve value, clamped to at least one. The
curve input is clamped to its first and last key times, so depths outside the
configured range use endpoint values.

The room's difficulty budget is:

```text
enemy count * difficulty budget per enemy
```

Weighted random selection chooses among options whose difficulty score keeps
the remaining batch within the remaining budget. If a configuration cannot
fit the budget exactly, the lowest-score valid option is used so the requested
enemy count is still produced. Difficulty scores do not scale with depth;
depth increases difficulty only by increasing enemy count.

The initial scene configuration will use the existing `cat_robot` and
`Turret` prefabs, with provisional relative scores of `2` and `1` and equal
weights. These values remain Inspector-editable tuning data.

## Defeat detection

The existing `EnemyHealthScript` will expose a one-shot defeat notification
through a small optional enemy-layer interface. It will notify before calling
the existing `IEnemyHealth.Die()` implementation, so animation cleanup delays
do not delay encounter completion.

For prefabs without the optional notification, the spawner also treats a
tracked instance becoming destroyed as defeated. Spawner-owned cleanup
unsubscribes and clears tracking before destroying instances, preventing room
transitions or shutdown from being counted as kills.

The selected regular prefabs must therefore retain their existing health and
death behavior. Boss scripts are not changed; the shared health notification
does not alter boss behavior and the boss room does not use this spawner
encounter flow.

## Room-layer integration

`RoomNavigator.ApplyRoom()` will stop calling the unconditional
`ResetForRoom()` API. It will instead pass the logical room position and
structural depth to the spawner. The navigator will subscribe to the spawner's
encounter-cleared notification and only unlock doors for the currently visible
room.

`Room.SetDoorState` remains the single door-state application point. The room
layer decides which doors are present and connected; the enemy layer only
reports whether the encounter is complete.

## Scene and asset changes

- Update `RoomGen.unity` to configure the new spawner fields.
- Replace the `TempEnemy` option with the existing killable regular enemy
  prefabs.
- Preserve all Unity `.meta` files.
- Do not delete `Prefabs/TempEnemy.prefab` unless separately requested.

## Verification

No tests will be added. Validation will be performed by code inspection and,
when Unity is available:

1. Enter the depth-zero room and confirm the configured count spawns.
2. Confirm all connected doors remain locked while enemies are active.
3. Defeat the batch and confirm doors unlock exactly once.
4. Revisit the cleared room and confirm no enemies respawn.
5. Generate rooms at different depths and confirm the count follows the
   Inspector curve rather than visit order.
6. Confirm the scene contains no `TempEnemy` spawner reference and that boss
   and shop assets remain unchanged.
