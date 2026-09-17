# Linear Room Generation Design

## Goal

Make generated room maps read as a primary linear route with occasional
side branches and dead ends, while preserving the existing in-memory map
contract used by the room presentation and minimap systems.

## Scope

The change is limited to `Scripts/RoomGenerator.cs`. It will:

- add a serialized branch-chance setting, defaulting to a low value (20%);
- treat one compatible door on each newly placed room as the continuation of
  the current route;
- enqueue additional doors only when the branch chance allows them;
- process the continuation before optional branch work so the main route grows
  before side branches;
- mark skipped optional doors as terminated, keeping `ConnectedDoors` and
  `TerminatedDoors` consistent.

Room prefab assets, visible-room instantiation, player movement, and minimap
presentation are outside this increment.

## Architecture and data flow

`RoomGenerator` will keep its existing grid placement, compatibility checks,
room limits, termination curve, and weighted prefab selection. Each pending
`RoomConnection` will carry whether it is a branch connection. The unresolved
connection queue will prefer non-branch work, and continuation connections will
be inserted ahead of branch connections.

After placing a room, the required incoming door is marked connected. Of the
remaining prefab doors, one is selected as the continuation and queued as
non-branch work. Every other door is evaluated independently: if a random roll
is below `branchChance`, it is queued as branch work; otherwise it is marked
terminated immediately. This keeps a room with multiple physical door
references from silently becoming an untracked branch in the generated graph.

If `branchChance` is zero, generation follows only continuation doors (subject
to available prefabs and the existing depth/room limits). Increasing it permits
more side branches without changing the map's maximum size. A value is clamped
to the valid 0–1 range during configuration sanitization.

## Failure handling

If no compatible candidate can be placed for a pending connection, the current
termination behavior is retained. Existing occupied-neighbor checks continue
to reject mismatched door layouts. A skipped or failed connection is marked
terminated exactly once, so it cannot be retried indefinitely.

## Verification

No automated tests will be added or run because this directory has no test
framework and `AGENT.md` explicitly forbids adding or running tests unless
requested. Verification will be done with read-only checks of the changed C#
file and, when a Unity Editor is available, by generating maps at branch-chance
values 0, 0.2, and 1 and confirming that the generated map remains valid and
that lower values visibly reduce branching.
