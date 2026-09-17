# Holographic Room Map Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Give the generated-room map a readable holographic sci-fi presentation without changing room generation or map topology.

**Architecture:** Keep `RoomMinimap` responsible for all runtime UI creation and drawing. Add layered background, framing, labels, legend, and glow effects around the existing `contentRoot`; continue using `GeneratedMap` and `ConnectedDoors` as the only map data source.

**Tech Stack:** Unity 6000.3.11f1, uGUI `Image`, `Text`, `Outline`, `Shadow`, CanvasScaler, runtime-generated 1×1 white sprite.

## Global Constraints

- Modify only `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- Keep `RoomGenerator` as an in-memory map generator; do not instantiate room prefabs.
- Keep `M` as the map visibility toggle.
- Preserve the existing generated-room coordinates and connected-door rendering logic.
- Do not add or run tests because `AGENT.md` forbids them unless explicitly requested.
- Do not commit before user approval.

### Task 1: Add holographic panel chrome

**Files:**
- Modify: `Scripts/RoomMinimap.cs`

**Interfaces:**
- Consumes: the existing runtime Canvas, panel, content root, and white sprite.
- Produces: a dark translucent panel with cyan frame, header, subtitle, and footer hint.

- [ ] Add serialized layout constants for header/footer heights and create layered `Image` objects for the panel border and header divider.
- [ ] Create uppercase `Text` labels using the built-in Unity font: `ROOM MAP // GENERATED`, `M  CLOSE`, and a room count/status label.
- [ ] Set `contentRoot` below the header and above the footer so map nodes never overlap the UI chrome.

### Task 2: Add holographic map styling

**Files:**
- Modify: `Scripts/RoomMinimap.cs`

**Interfaces:**
- Consumes: existing room markers, connections, and room-type colors.
- Produces: neon-like node and connector layers with readable contrast.

- [ ] Draw a subtle grid/scanline field behind the map using low-alpha runtime `Image` strips.
- [ ] Add a dim glow line behind each connector and a cyan-tinted foreground line.
- [ ] Add dark separation outlines to every room node and a cyan/white ring to the origin node.
- [ ] Keep the current room-type palette but tune it toward neon cyan, violet, amber, green, and coral.

### Task 3: Add a room-type legend

**Files:**
- Modify: `Scripts/RoomMinimap.cs`

**Interfaces:**
- Consumes: `RoomType` color mapping.
- Produces: a compact footer legend that explains every node color.

- [ ] Create one swatch and one short label for each `RoomType` in a single horizontal footer row.
- [ ] Use the same `GetRoomColor` values for legend swatches and room markers.
- [ ] Keep all legend graphics raycast-disabled and destroy them with the runtime Canvas.

### Task 4: Verify the visual pass

**Files:**
- Inspect: `Scripts/RoomMinimap.cs`, `RoomGen.unity`

- [ ] Refresh Unity and confirm there are no compile errors.
- [ ] Enter Play mode and confirm the map begins hidden.
- [ ] Toggle the map through the `M` input path and capture the expanded view.
- [ ] Confirm the header, frame, grid, glow, legend, and room graph are visible without obscuring the generated layout.
- [ ] Confirm marker count and connector count still match `GeneratedMap` and connected edges.
- [ ] Stop Play mode and confirm the Unity Console has zero errors.
