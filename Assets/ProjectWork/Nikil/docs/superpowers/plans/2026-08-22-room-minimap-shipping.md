# Room Minimap Shipping Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to execute this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Package the current generated-room minimap and its supporting Nikil Unity assets into one reviewed, reproducible commit without capturing unrelated workspace changes.

**Architecture:** Keep `RoomGenerator` as the in-memory topology source and `RoomMinimap` as the runtime/Scene view presentation layer. Ship the existing auto-fit map behavior for bounded maps; large-map zoom/pan is a follow-up and is not part of this commit. Commit the complete intended `Assets/ProjectWork/Nikil` Unity content tree while excluding agent instructions, verification screenshots, and planning-only files.

**Tech Stack:** Unity 6000.3.11f1, C#, Unity UI (`Canvas`, `CanvasScaler`, `Image`, `Outline`), Unity Editor Scene view gizmos, Git.

## Global Constraints

- Modify only `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- `RoomGenerator` remains an in-memory `GeneratedMap` generator and does not instantiate room prefabs for the map.
- Include Unity `.meta` files beside every shipped asset.
- Do not add or run tests because `AGENT.md` forbids them unless explicitly requested.
- Do not stage or commit `_Recovery`, `Packages`, `ProjectSettings`, `UIElementsSchema`, or any other path outside `Nikil`.
- Do not stage `AGENT.md`, `AGENTS.md`, their `.meta` files, `docs/`, `docs.meta`, or generated `room-map-*.png` verification captures.
- Do not commit until the user explicitly approves the staged diff.
- Do not push until the user explicitly requests a push after the commit.
- Release scope accepts the current auto-fit behavior; arbitrary-size maps require a later zoom/pan change.

---

### Task 1: Lock the release scope and inventory the workspace

**Files:**
- Inspect: `Assets/ProjectWork/Nikil/`
- Inspect: repository root status and history

**Interfaces:**
- Produces: an explicit include/exclude boundary for the release commit.
- Consumes: the current untracked Unity content and unrelated dirty paths reported by Git.

- [ ] **Step 1: Confirm the repository root and all dirty paths**

Run from the repository root:

```bash
rtk git rev-parse --show-toplevel
rtk git status --short --untracked-files=all
rtk git diff --name-only
```

Expected: the repository root is `MILANGame2026`; Unity content under `Assets/ProjectWork/Nikil` is untracked in the current checkout, while `_Recovery`, `Packages`, `ProjectSettings`, and `UIElementsSchema` are outside the approved scope.

- [ ] **Step 2: Confirm the intended Unity content tree**

Run:

```bash
rtk find Assets/ProjectWork/Nikil -maxdepth 2 -type f | sort
```

The release include set is:

```text
Assets/ProjectWork/Nikil/Blender/
Assets/ProjectWork/Nikil/Materials/
Assets/ProjectWork/Nikil/Player/
Assets/ProjectWork/Nikil/Prefabs/
Assets/ProjectWork/Nikil/Rooms/
Assets/ProjectWork/Nikil/Scripts/
Assets/ProjectWork/Nikil/RoomGen.unity
Assets/ProjectWork/Nikil/Blender.meta
Assets/ProjectWork/Nikil/Materials.meta
Assets/ProjectWork/Nikil/Player.meta
Assets/ProjectWork/Nikil/Prefabs.meta
Assets/ProjectWork/Nikil/Rooms.meta
Assets/ProjectWork/Nikil/Scripts.meta
Assets/ProjectWork/Nikil/RoomGen.unity.meta
```

Exclude the agent-only files, planning files, and generated screenshots listed in Global Constraints.

- [ ] **Step 3: Record the known product boundary**

Record in the release notes or handoff that `RoomMinimap` auto-fits large graphs by reducing cell size. Do not claim zoom/pan support in this release.

### Task 2: Audit the final minimap implementation

**Files:**
- Inspect: `Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs`
- Inspect: `Assets/ProjectWork/Nikil/Scripts/RoomGenerator.cs`
- Inspect: `Assets/ProjectWork/Nikil/RoomGen.unity`

**Interfaces:**
- Consumes: the generated map, connected doors, serialized Inspector appearance fields, and the active `RoomGen` scene.
- Produces: a checked implementation scope ready for Unity verification.

- [ ] **Step 1: Verify the runtime and editor surfaces**

Run:

```bash
rtk rg -n "ExecuteAlways|showScenePreview|OnDrawGizmos|ScreenSpaceOverlay|mKey|roomColor|DrawMarker|CreateLine" Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs
```

Expected: `RoomMinimap` has Inspector-backed appearance fields, edit-mode Scene view drawing, a runtime Screen Space overlay, and the `M` visibility toggle.

- [ ] **Step 2: Verify the removed visual layers are absent**

Run:

```bash
rtk rg -n -i "RoomMinimapFrame|CreateFrame|frameColor|frameThickness|Glow|markerGlow|connectorGlow" Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs
```

Expected: no output.

- [ ] **Step 3: Verify stale room-mesh generation references are absent**

Run:

```bash
rtk rg -n "RoomMeshGen|roomgenmesh" Assets/ProjectWork/Nikil || true
```

Expected: no C# or scene reference for the removed room mesh generator.

### Task 3: Verify the Unity Editor behavior

**Files:**
- Inspect: `Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs`
- Inspect: `Assets/ProjectWork/Nikil/RoomGen.unity`

**Interfaces:**
- Consumes: the approved Unity instance and the active `RoomGen` scene.
- Produces: compile, console, edit-mode, and runtime evidence for the staged release.

- [ ] **Step 1: Refresh and compile the Unity scripts**

Use Unity MCP to refresh `Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs` and wait for `mcpforunity://editor/state` to report `data.advice.ready_for_tools: true`.

Then validate:

```text
URI: Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs
Level: standard
```

Expected: `errors: 0`. The existing heuristic warning about string concatenation in `Update` may remain and must be reported rather than silently treated as a clean lint result.

- [ ] **Step 2: Check the Unity Console**

Read the Unity Console with error filtering and stack traces enabled.

Expected: zero Unity error entries.

- [ ] **Step 3: Check the edit-mode preview**

With `RoomGen.unity` stopped, select `RoomGenerator` and confirm:

1. the Scene view preview is visible when `showScenePreview` is enabled;
2. the generated map is in memory only;
3. marker count equals `GeneratedRoomCount`;
4. every marker has an `Outline` component;
5. there are zero glow objects and zero frame objects;
6. all marker fills use the single `roomColor` value.

- [ ] **Step 4: Check runtime behavior**

Enter Play mode and confirm:

1. the runtime canvas uses `ScreenSpaceOverlay`;
2. the panel starts hidden;
3. pressing `M` shows and hides the panel;
4. generated marker and connector counts match the generated topology;
5. the Unity Console remains free of errors after entering and exiting Play mode.

### Task 4: Stage only the reviewed release content

**Files:**
- Add: the approved Unity content directories and root scene listed in Task 1.
- Exclude: agent instructions, plan documents, verification screenshots, and all paths outside `Nikil`.

**Interfaces:**
- Consumes: the clean audit and Unity verification from Tasks 1–3.
- Produces: a reviewable Git index containing only the intended Nikil project content.

- [ ] **Step 1: Stage the Unity content explicitly from the repository root**

Run:

```bash
rtk git add -- \
  Assets/ProjectWork/Nikil/Blender \
  Assets/ProjectWork/Nikil/Blender.meta \
  Assets/ProjectWork/Nikil/Materials \
  Assets/ProjectWork/Nikil/Materials.meta \
  Assets/ProjectWork/Nikil/Player \
  Assets/ProjectWork/Nikil/Player.meta \
  Assets/ProjectWork/Nikil/Prefabs \
  Assets/ProjectWork/Nikil/Prefabs.meta \
  Assets/ProjectWork/Nikil/Rooms \
  Assets/ProjectWork/Nikil/Rooms.meta \
  Assets/ProjectWork/Nikil/Scripts \
  Assets/ProjectWork/Nikil/Scripts.meta \
  Assets/ProjectWork/Nikil/RoomGen.unity \
  Assets/ProjectWork/Nikil/RoomGen.unity.meta
```

Do not use `git add .` or `git add -A` because the repository has unrelated dirty paths outside `Nikil`.

- [ ] **Step 2: Confirm the staged boundary**

Run:

```bash
rtk git diff --cached --check
rtk git diff --cached --stat
rtk git diff --cached --name-only
```

Expected: no whitespace errors; every staged path is under `Assets/ProjectWork/Nikil`; no `AGENT.md`, `AGENTS.md`, `docs/`, screenshot, `_Recovery`, `Packages`, `ProjectSettings`, or `UIElementsSchema` path is staged.

- [ ] **Step 3: Review the complete staged diff**

Run:

```bash
rtk git diff --cached -- Assets/ProjectWork/Nikil/Scripts/RoomMinimap.cs Assets/ProjectWork/Nikil/Scripts/RoomGenerator.cs Assets/ProjectWork/Nikil/RoomGen.unity
```

Confirm the diff contains the minimap behavior and intended scene/script assets without changes to room-generation rules or unrelated project settings.

### Task 5: Commit only after explicit approval

**Files:**
- Commit: the reviewed staged `Assets/ProjectWork/Nikil` Unity content.

**Interfaces:**
- Consumes: the approved staged index from Task 4.
- Produces: one atomic commit containing the reviewed feature and its required Unity assets.

- [ ] **Step 1: Request approval using the staged summary**

Show the user the staged file boundary, staged diff summary, Unity verification results, and the known large-map limitation. Do not commit before the user explicitly approves that exact staged scope.

- [ ] **Step 2: Create the atomic commit after approval**

Run:

```bash
rtk git commit -m "Ship generated room minimap"
```

Expected: Git creates one commit and reports the committed paths.

- [ ] **Step 3: Verify the commit and remaining workspace state**

Run:

```bash
rtk git show --stat --oneline --decorate HEAD
rtk git status --short --untracked-files=all
```

Expected: `HEAD` is the new minimap commit; excluded agent artifacts and unrelated outside-scope changes remain uncommitted and are reported separately; no push is performed.

### Task 6: Handoff and follow-up

**Files:**
- Inspect: the new commit and Unity scene.

- [ ] **Step 1: Report the shipped scope**

Report the commit hash, Unity verification results, included asset boundary, excluded workspace paths, and the fact that no push occurred.

- [ ] **Step 2: Record the next map-scale improvement**

Track zoom/pan or a scrollable map viewport as a separate follow-up change. It is not included in the shipping commit because the current release only guarantees auto-fit behavior.

## Self-Review

- Spec coverage: Tasks 1–2 define the release boundary and audit every current minimap behavior; Task 3 verifies edit and runtime behavior; Tasks 4–5 stage and commit only reviewed content; Task 6 documents handoff and the large-map follow-up.
- Placeholder scan: no `TODO`, `TBD`, or unspecified implementation step is required.
- Type/path consistency: all commands use the repository root path `Assets/ProjectWork/Nikil`, and the inspected runtime file is `Scripts/RoomMinimap.cs`.
- Safety check: the plan never uses a broad `git add .`, never touches outside-scope files, and places an explicit approval gate before `git commit`.
