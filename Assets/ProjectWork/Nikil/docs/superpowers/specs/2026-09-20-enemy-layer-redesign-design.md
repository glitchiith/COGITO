# Weighted Branch-Budget Enemy Spawning Design

## Goal

Spawn a procedural group of regular enemies in each uncleared non-boss room.
The room's budget grows with depth within its branch. Enemy profile weights
choose which enemies spend that budget, while per-profile cost and room caps
constrain the group. Connected doors stay locked until the group is defeated,
and cleared rooms stay clear when revisited.

The prototype uses the six current enemy types: CatBot, Shooterbot, Drone,
Drone2, Turret, and Spider. Spider is part of the same weighted profile pool.

## Scope

- Use one `EnemyProfiles` asset containing one profile per enemy type.
- Use the existing `difficultyScore` as that profile's budget cost; do not add
  a second cost field.
- Expose an `AnimationCurve` on `EnemySpawner` to convert branch depth to room
  budget points.
- Repeatedly select eligible profiles by relative weight until no more fit the
  remaining budget or their per-room caps are reached.
- Raycast from above each selected spawn point to place enemies on the ground.
- Lock connected doors during an uncleared room encounter and unlock them when
  all spawned enemy objects have completed their death/removal routine.
- Persist clear state on `GeneratedRoomData` so revisiting a room never
  respawns enemies.
- Apply regular enemy encounters to non-boss rooms; leave boss behavior
  unchanged.

## Non-goals

- No authored encounter recipes or guaranteed enemy pairings in this prototype.
- No fixed enemy count or wave system; the budget, profile costs, and caps
  determine group size, while weights determine composition.
- No changes to enemy AI, damage, health, or stun behavior.
- No use of room-type weights for enemy selection; those weights continue to
  control room-layout generation only.
- No role-based placement, spawn formations, or changes to the boss encounter.

## Architecture

`RoomGenerator` owns global and branch-local room depths. `RoomNavigator` owns
the active logical room and its door state. `EnemySpawner` receives the branch
depth, creates one group, and reports when that group has been removed.

```text
RoomGenerator
    -> GeneratedRoomData { GridPosition, Depth, BranchDepth, IsCleared }
    -> RoomNavigator locks connected doors
    -> EnemySpawner.EnterRoom(BranchDepth)
    -> EnemySpawner reports encounter cleared
    -> RoomNavigator marks the room cleared and unlocks its doors
```

The spawner does not need to query `RoomGenerator`; the navigator passes the
branch depth and uses the existing `GeneratedRoomData.IsCleared` state to
prevent respawns.

## Data and branch depth

Each profile supplies a prefab, selection weight, budget cost (`difficultyScore`),
and `maxSpawnedPerRoom`. A zero weight disables a profile. A profile with no
remaining cap or a cost greater than the remaining room budget is not eligible.
Each configured enemy type appears once in the profile list; duplicate prefab
entries would unintentionally increase its effective weight.

The current profile entries, including Spider, have zero weights, costs, and
caps. Those values and the room-budget curve need to be configured before the
prototype can spawn enemies; this design does not invent balance values.

`RoomGenerator` currently stores global `Depth`, which remains responsible for
map-generation limits and termination. Add a separate `BranchDepth` for the
budget curve:

- The start room begins at branch depth 0.
- The first room on a side branch begins at 0.
- A continuation room increments its source room's branch depth.
- A new side branch resets its first room to 0.

The room-budget curve takes the integer `BranchDepth` as its input and returns
budget points as its output. The curve is evaluated when that logical room is
first entered; the resulting group is not rerolled on re-entry.

The curve should be authored to increase along each branch. Its values and the
six profiles' weights, costs, and caps are Inspector tuning data; no balance
numbers are prescribed here.

## Weighted budget selection

For an uncleared room, calculate:

```text
remainingBudget = max(0, roomBudgetCurve.Evaluate(branchDepth))
```

While an eligible profile remains, choose one at random in proportion to its
weight, spawn it, increment its per-room count, and subtract its budget cost.
Repeat until no profile can be selected. This allows repeated picks of the same
profile, bounded by `maxSpawnedPerRoom`; it does not guarantee that all budget
points are spent exactly.

A profile is eligible only when its prefab is assigned, its weight and cost are
positive, its cap is not reached, and its cost fits the remaining budget. Do
not charge budget or count toward the cap for an enemy that failed to spawn.

Each placement uses a room spawn point and a downward ground raycast. If a
raycast misses, warn and try another available point. Reuse of valid points is
allowed when the budget calls for more enemies than there are markers. If no
valid placement or eligible profile exists, stop spawning. If no enemies were
created, clear the room and unlock its doors immediately to prevent a softlock.

## Room lifecycle and door locking

`GeneratedRoomData` already stores `IsCleared` and provides `MarkCleared()`.
Use that room-owned state rather than maintaining a second cleared-room set in
the enemy layer.

On entry, `RoomNavigator` applies the room's door layout with no connected doors
unlocked when `IsCleared` is false, then asks `EnemySpawner` to spawn the group.
`RoomDoorTrigger` already requires an unlocked door before navigation, so the
player cannot leave during the encounter. When all tracked enemy objects have
been destroyed, mark the room cleared and unlock its connected doors if it is
still the visible room. On later visits, skip spawning and unlock its connected
doors immediately.

The project reuses a single visible `Room` while `RoomNavigator` moves through
logical grid positions. Encounter state therefore belongs to each
`GeneratedRoomData`, not to the visible room object.

Current enemy death code has different cleanup timing and no common defeat
event. Track the spawned root objects until Unity reports them destroyed. Door
unlocking will wait for any existing death animation or delayed cleanup to
finish; this avoids requiring edits to the enemy scripts for the prototype.

## Acceptance criteria

1. The budget curve uses branch depth, not global map depth or visit count.
2. Main and side branches each start their own budget progression at depth 0.
3. Profile selection probability is proportional to weight among profiles that
   fit the remaining budget and cap.
4. No profile exceeds `maxSpawnedPerRoom`, and no failed placement spends
   budget.
5. Every successful enemy placement comes from a downward raycast hit.
6. Connected doors remain locked until every spawned enemy object is destroyed.
7. Clearing a room opens its connected doors and prevents enemy respawns on
   later visits.
8. Invalid weights, costs, caps, or spawn points cannot permanently lock the
   player in a room.

## Verification

No automated tests are requested. When implemented, validate in Unity that:

1. A room at branch depth 0 receives the curve's depth-0 budget.
2. Budget increases according to the curve along the main branch and resets at
   each side-branch start.
3. Profile weights, costs, and caps change the spawned group as configured.
4. Enemies appear on raycasted ground, and doors stay locked until all are
   removed.
5. Cleared rooms remain empty and open on revisit.
6. Empty or invalid spawn configuration opens the room rather than soft-locking
   the player.
