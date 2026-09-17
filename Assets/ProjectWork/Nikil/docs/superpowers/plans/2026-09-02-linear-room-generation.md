# Linear Room Generation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Bias the generated room graph toward one primary route with occasional configurable side branches.

**Architecture:** Extend `RoomGenerator`'s pending connection records with a branch flag. After each room placement, select one outgoing door as the continuation and enqueue optional doors only when `branchChance` allows; process non-branch connections before branch connections. Preserve the existing grid placement, compatibility checks, weighted prefab selection, and room limits.

**Tech Stack:** Unity C#, `MonoBehaviour`, existing `Room`, `GeneratedRoomData`, and `RoomDoors` types.

## Global Constraints

- Modify only files under `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- Keep the generator's `GeneratedMap` in-memory; do not instantiate room prefabs.
- Keep `RoomCollider` out of generation logic.
- Do not add or run automated tests unless explicitly requested; verify with static checks available in this directory.
- Do not commit implementation changes without user approval.

---

### Task 1: Add main-path-biased pending connection generation

**Files:**
- Modify: `Scripts/RoomGenerator.cs`

**Interfaces:**
- Consumes: existing `GeneratedRoomData`, `RoomDoors`, `GetIndividualDoors`, and `GenerateConnection` flow.
- Produces: serialized `branchChance` setting, branch-aware `RoomConnection` records, and a generated map whose non-branch route is processed before optional branches.

- [ ] **Step 1: Add branch configuration and connection metadata**

Add `[SerializeField, Range(0f, 1f)] private float branchChance = 0.2f;` under the generation settings. Add `public bool IsBranch;` to the private `RoomConnection` class.

- [ ] **Step 2: Prefer non-branch work when selecting the next connection**

Replace the random unresolved-connection index in `Generate` with a scan that selects the first connection where `IsBranch` is false, falling back to index zero when only branch work remains:

```csharp
int connectionIndex = FindNextConnectionIndex();
RoomConnection connection = unresolvedConnections[connectionIndex];
unresolvedConnections.RemoveAt(connectionIndex);
```

Implement `FindNextConnectionIndex` as a private method that returns the first non-branch index or zero.

- [ ] **Step 3: Route the start room through the enqueue helper**

After adding the generated start room, call `EnqueueOutgoingConnections(generatedStartRoom, RoomDoors.None, false)` instead of adding every start-room door directly.

- [ ] **Step 4: Route newly placed rooms through the same helper**

In `TryPlaceFromCandidates`, replace the loop that enqueues every non-required door with:

```csharp
EnqueueOutgoingConnections(generatedCandidate, requiredDoor, connection.IsBranch);
```

Implement `EnqueueOutgoingConnections` to collect doors excluding `incomingDoor`, select one random continuation door, enqueue it with the source branch flag, enqueue each other door as a branch only when `Random.value < branchChance`, and call `room.MarkTerminated(door)` for skipped doors.

- [ ] **Step 5: Clamp branch configuration during validation**

At the start of `ValidateConfiguration`, clamp the serialized value with `branchChance = Mathf.Clamp01(branchChance);` before the existing validation checks.

- [ ] **Step 6: Verify the focused change**

Run:

```bash
rtk git diff --check
rtk rg -n "branchChance|IsBranch|FindNextConnectionIndex|EnqueueOutgoingConnections" Scripts/RoomGenerator.cs
```

Expected: no whitespace errors, and each new symbol appears in the intended generator flow. If Unity is available, open `RoomGen.unity` and generate maps with branch chance 0, 0.2, and 1 to confirm lower values produce fewer side branches without console errors.
