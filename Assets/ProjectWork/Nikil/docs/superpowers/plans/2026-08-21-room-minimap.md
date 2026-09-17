# Generated Room Minimap Implementation Plan

> **For agentic workers:** Execute this plan inline in the current workspace. Do not commit; `AGENT.md` requires approval before commits.

**Goal:** Display the complete runtime-generated room graph as a permanent top-right minimap in `RoomGen.unity`.

**Architecture:** Keep `RoomGenerator` responsible for topology generation and expose its configured grid offsets through a read-only public method. Add a `RoomMinimap` component that waits for `GeneratedMap`, creates a screen-space overlay Canvas, and draws room markers/connectors from the map. Attach the component to the existing `RoomGenerator` scene object.

**Tech Stack:** Unity 6000.3.11f1, C#, `UnityEngine.UI`, `CanvasScaler`, runtime-created `Image` and `Outline` components.

## Global Constraints

- Modify only `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- Keep `RoomGenerator` as an in-memory map generator; do not instantiate room prefabs for the minimap.
- Keep the minimap permanently visible in the top-right corner.
- Show every room in `GeneratedMap` immediately after generation.
- Highlight grid position `(0, 0)` as the current/start room; do not add player-room tracking in this change.
- Keep Unity `.meta` files beside their assets.
- Do not add or run tests because `AGENT.md` forbids them unless explicitly requested.
- Do not commit before user approval.

---

### Task 1: Expose configured room-grid offsets

**Files:**
- Modify: `Scripts/RoomGenerator.cs` at the existing `GetGridOffset` method near the end of the file.

**Interfaces:**
- Produces: `public Vector2Int GetGridOffset(RoomDoors door)`, returning the same serialized cardinal offset currently used internally by generation.

- [ ] **Step 1: Change only the method visibility**

Change:

```csharp
private Vector2Int GetGridOffset(RoomDoors door)
```

to:

```csharp
public Vector2Int GetGridOffset(RoomDoors door)
```

Leave the switch expression and all generation call sites unchanged.

- [ ] **Step 2: Verify the interface and no accidental generator changes**

Run:

```bash
rtk rg -n "public Vector2Int GetGridOffset|private Vector2Int GetGridOffset|GetGridOffset\(" Scripts/RoomGenerator.cs
```

Expected: one public declaration and the existing internal call sites; no second declaration.

### Task 2: Add the runtime minimap component

**Files:**
- Create: `Scripts/RoomMinimap.cs`
- Create: `Scripts/RoomMinimap.cs.meta` with GUID `87d534a078914f90b0a0e981e02ac2ec`.

**Interfaces:**
- Consumes: `RoomGenerator.GeneratedMap`, `GeneratedRoomData.GridPosition`, `GeneratedRoomData.RoomType`, `GeneratedRoomData.ConnectedDoors`, and `RoomGenerator.GetGridOffset(RoomDoors)`.
- Produces: a permanent runtime overlay with one marker per generated room and one connector per connected room pair.

- [ ] **Step 1: Define the component and serialized layout values**

Create `RoomMinimap : MonoBehaviour` with `[RequireComponent(typeof(RoomGenerator))]`, these serialized fields, and these defaults:

```csharp
[SerializeField] private Vector2 panelReferenceSize = new Vector2(240f, 240f);
[SerializeField, Min(0f)] private float screenMargin = 24f;
[SerializeField, Min(1f)] private float panelPadding = 24f;
[SerializeField, Min(1f)] private float markerSize = 10f;
[SerializeField, Min(0.5f)] private float connectorThickness = 2f;
[SerializeField, Min(1f)] private float maxCellSize = 36f;
```

Use private runtime fields for `RoomGenerator`, `Canvas`, panel `RectTransform`,
runtime white `Sprite`, and a `mapBuilt` flag.

- [ ] **Step 2: Create the runtime Canvas and panel**

In `Awake`, cache the required `RoomGenerator` and create a child-independent
`RoomMinimapCanvas` GameObject with `Canvas`, `CanvasScaler`, and
`GraphicRaycaster` components. Configure:

```csharp
canvas.renderMode = RenderMode.ScreenSpaceOverlay;
canvas.sortingOrder = 100;
scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
scaler.referenceResolution = new Vector2(1920f, 1080f);
scaler.matchWidthOrHeight = 0.5f;
```

Create `RoomMinimapPanel` as a child with a `RectTransform` and `Image`, anchor
and pivot it to `(1, 1)`, set its size to `panelReferenceSize`, and set its
anchored position to `(-screenMargin, -screenMargin)`. Use a dark translucent
background and disable raycast targets on generated graphics.

- [ ] **Step 3: Create the reusable runtime drawing sprite**

Create a 1x1 white `Texture2D`, apply a white pixel, create a full-texture
`Sprite` with `Sprite.Create`, and reuse that sprite for the panel, markers, and
connectors. Mark the temporary texture and sprite `HideAndDontSave`. Destroy
them in `OnDestroy` when the application is playing.

- [ ] **Step 4: Wait for generation without depending on Start ordering**

In `Update`, return when `mapBuilt` is true or `GeneratedRoomCount` is zero.
When the count becomes positive, call `BuildMinimap()` once and set
`mapBuilt = true` after a successful build. An empty or unavailable map must
leave the panel empty without logging errors.

- [ ] **Step 5: Calculate fitted marker positions**

In `BuildMinimap`, find the minimum and maximum `GridPosition` values in the
map. Use the panel content area (`panelReferenceSize - 2 * panelPadding`) and
calculate:

```csharp
int spanX = Mathf.Max(1, max.x - min.x);
int spanY = Mathf.Max(1, max.y - min.y);
float cellSize = Mathf.Min(
    maxCellSize,
    contentWidth / spanX,
    contentHeight / spanY);
Vector2 center = new Vector2(
    (min.x + max.x) * 0.5f,
    (min.y + max.y) * 0.5f);
Vector2 localPosition = (gridPosition - center) * cellSize;
```

Use a centered child `RectTransform` for drawing so both negative and positive
grid coordinates fit symmetrically.

- [ ] **Step 6: Draw connectors before markers**

Iterate the map and the four cardinal doors. For each connected door, calculate
the target coordinate using `roomGenerator.GetGridOffset(door)`. Skip missing
targets. Use an ordered pair key made from the two grid coordinates so the
opposite side cannot create a duplicate. Draw a centered `Image` whose width is
the distance between endpoints, height is `connectorThickness`, and rotation is
`Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg`.

- [ ] **Step 7: Draw and color room markers**

Create one square `Image` per map entry at its fitted local position. Use these
colors:

```text
DEADEND   orange
CORNER    yellow
CORRIDOR  blue
T_SHAPE   purple
JUNCTION  green
```

Add a white `Outline` to the marker at `Vector2Int.zero` and increase its size
slightly so the start/current room is unambiguous.

- [ ] **Step 8: Ensure lifecycle cleanup is safe**

Destroy the runtime Canvas in `OnDestroy`. Destroy the generated Sprite and its
Texture2D only during play mode, avoiding editor-time destruction errors.

### Task 3: Attach the component to the active scene

**Files:**
- Modify: `RoomGen.unity` on the existing `RoomGenerator` GameObject.

**Interfaces:**
- Consumes: `Scripts/RoomMinimap.cs` GUID `87d534a078914f90b0a0e981e02ac2ec`.
- Produces: a serialized `RoomMinimap` component with the approved default layout values.

- [ ] **Step 1: Add the component file ID to the GameObject**

Add `{fileID: 77377919}` to the `m_Component` list for GameObject `77377916`.

- [ ] **Step 2: Add the serialized MonoBehaviour block**

Add a `!u!114` block with file ID `77377919`, script GUID
`87d534a078914f90b0a0e981e02ac2ec`, and these serialized values:

```yaml
panelReferenceSize: {x: 240, y: 240}
screenMargin: 24
panelPadding: 24
markerSize: 10
connectorThickness: 2
maxCellSize: 36
```

Do not add a Canvas, EventSystem, or room prefab instance to the scene; the
component creates only its overlay UI at runtime.

### Task 4: Verify the minimap change

**Files:**
- Inspect: `Scripts/RoomGenerator.cs`
- Inspect: `Scripts/RoomMinimap.cs`
- Inspect: `RoomGen.unity`

- [ ] **Step 1: Run static reference checks**

Run:

```bash
rtk rg -n "RoomMinimap|87d534a078914f90b0a0e981e02ac2ec|GeneratedMap|GetGridOffset" Scripts RoomGen.unity
```

Expected: the new component, scene attachment, public offset method, and map
read are all present. `RoomMeshGen` must not appear in the changed code.

- [ ] **Step 2: Inspect the final diff**

Run:

```bash
rtk git diff -- Scripts/RoomGenerator.cs Scripts/RoomMinimap.cs RoomGen.unity
rtk git status --short -- Scripts/RoomGenerator.cs Scripts/RoomMinimap.cs Scripts/RoomMinimap.cs.meta RoomGen.unity
```

Confirm that no files outside `Nikil` changed and no existing generation fields
or scene references were rewritten.

- [ ] **Step 3: Manually verify in Unity**

Open `RoomGen.unity`, enter Play mode, and confirm:

1. the top-right panel remains visible;
2. the number of markers equals the generated room count;
3. marker coordinates match the generated topology;
4. connected rooms have exactly one connector;
5. `(0, 0)` has the white outline;
6. the visible room/player behavior is unchanged;
7. the Unity Console has no errors.

No commit is made until the user explicitly approves it.

