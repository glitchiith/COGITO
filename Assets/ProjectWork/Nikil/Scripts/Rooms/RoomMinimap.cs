using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Serialization;

[ExecuteAlways]
[RequireComponent(typeof(RoomGenerator))]
public sealed class RoomMinimap : MonoBehaviour
{
    #region Configuration

    [Header("Layout")]
    [SerializeField] private Vector2 panelReferenceSize = new Vector2(1400f, 760f);
    [SerializeField, Min(0f)] private float screenMargin = 24f;
    [SerializeField, Min(1f)] private float panelPadding = 56f;
    [SerializeField, Min(1f)] private float markerSize = 28f;
    [SerializeField, Min(0.5f)] private float connectorThickness = 6f;
    [SerializeField, Min(1f)] private float maxCellSize = 140f;

    [Header("Panel")]
    [SerializeField] private Color panelColor = new Color(0.01f, 0.025f, 0.075f, 0.10f);

    [Header("Grid")]
    [SerializeField] private Color gridColor = new Color(0.1f, 0.42f, 0.72f, 0.12f);
    [SerializeField, Min(1f)] private float gridSpacing = 56f;

    [Header("Connections")]
    [SerializeField] private Color connectorColor = new Color(0.35f, 0.88f, 1f, 0.92f);

    [Header("Markers")]
    [FormerlySerializedAs("originOutlineColor")]
    [SerializeField] private Color currentRoomOutlineColor = new Color(0.18f, 0.9f, 1f, 1f);
    [SerializeField] private Color roomOutlineColor = new Color(0.01f, 0.04f, 0.1f, 0.96f);
    [FormerlySerializedAs("originOutlineThickness")]
    [SerializeField, Min(0f)] private float currentRoomOutlineThickness = 5f;
    [SerializeField, Min(0f)] private float roomOutlineThickness = 3f;

    [Header("Room Color")]
    [SerializeField] private Color roomColor = new Color(0.22f, 0.7f, 1f, 1f);
    [SerializeField] private Color bossRoomColor = new Color(1f, 0.72f, 0.12f, 1f);

    [Header("Scene View Preview")]
    [SerializeField] private bool showScenePreview = true;
    [SerializeField] private Vector3 scenePreviewPosition = new Vector3(0f, 8f, 0f);
    [SerializeField] private Vector3 scenePreviewRotation = new Vector3(-90f, 0f, 0f);
    [SerializeField, Min(0.0001f)] private float scenePreviewScale = 0.01f;

    #endregion

    #region Runtime State

    private static readonly RoomDoors[] DoorDirections =
    {
        RoomDoors.North,
        RoomDoors.South,
        RoomDoors.East,
        RoomDoors.West
    };

    private RoomGenerator roomGenerator;
    private RoomNavigator roomNavigator;
    private Canvas minimapCanvas;
    private RectTransform panel;
    private RectTransform contentRoot;
    private Texture2D whiteTexture;
    private Sprite whiteSprite;
    private bool mapBuilt;
    private bool mapVisible;
    private bool previewDirty = true;
    private bool hasDisplayedCurrentPosition;
    private Vector2Int displayedCurrentPosition;
    private readonly Dictionary<Vector2Int, RectTransform> markerElements = new Dictionary<Vector2Int, RectTransform>();
    private readonly Dictionary<Vector2Int, Outline> markerOutlines = new Dictionary<Vector2Int, Outline>();
    private bool hasCurrentMarker;
    private Vector2Int currentMarkerPosition;

    private readonly struct ConnectionKey : System.IEquatable<ConnectionKey>
    {
        private readonly Vector2Int first;
        private readonly Vector2Int second;

        public ConnectionKey(Vector2Int left, Vector2Int right)
        {
            if (CompareGridPositions(left, right) <= 0)
            {
                first = left;
                second = right;
            }
            else
            {
                first = right;
                second = left;
            }
        }

        public bool Equals(ConnectionKey other)
        {
            return first == other.first && second == other.second;
        }

        public override bool Equals(object obj)
        {
            return obj is ConnectionKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (first.GetHashCode() * 397) ^ second.GetHashCode();
            }
        }
    }

    #endregion

    #region Unity Lifecycle

    private void OnEnable()
    {
        Setup();

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
            UnityEditor.SceneView.RepaintAll();
        }
#endif
    }

    private void OnDisable()
    {
        Cleanup();
    }

    private void Setup()
    {
        roomGenerator = GetComponent<RoomGenerator>();
        roomNavigator = GetComponent<RoomNavigator>();
        SanitizeConfiguration();

        if (!Application.isPlaying && roomGenerator.GeneratedRoomCount == 0)
            roomGenerator.Regenerate();

        if (Application.isPlaying || showScenePreview)
        {
            if (minimapCanvas == null)
                CreateCanvas(!Application.isPlaying);

            SetMapVisible(!Application.isPlaying);
            previewDirty = false;

            if (roomGenerator.GeneratedRoomCount > 0)
                mapBuilt = BuildMinimap();
        }
    }

    private void Update()
    {
        if (!Application.isPlaying)
        {
            if (previewDirty)
                RebuildScenePreview();

            if (showScenePreview
                && roomGenerator != null
                && roomGenerator.GeneratedRoomCount == 0)
            {
                roomGenerator.Regenerate();
            }
        }

        if (Application.isPlaying
            && Time.timeScale > 0f
            && Keyboard.current != null
            && Keyboard.current.tabKey.wasPressedThisFrame)
            SetMapVisible(!mapVisible);

        if (Application.isPlaying
            && roomNavigator != null
            && roomNavigator.IsInitialized)
        {
            Vector2Int currentPosition = roomNavigator.CurrentGridPosition;

            if (!hasDisplayedCurrentPosition || displayedCurrentPosition != currentPosition)
            {
                displayedCurrentPosition = currentPosition;
                hasDisplayedCurrentPosition = true;
                UpdateCurrentMarker();
            }
        }

        if (mapBuilt
            || contentRoot == null
            || roomGenerator == null
            || roomGenerator.GeneratedRoomCount == 0)
            return;

        mapBuilt = BuildMinimap();
    }

    private void OnDestroy()
    {
        Cleanup();
    }

    private void Cleanup()
    {
        DestroyCanvas();
        hasDisplayedCurrentPosition = false;
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying || !showScenePreview)
            return;

        if (roomGenerator == null)
            roomGenerator = GetComponent<RoomGenerator>();

        if (roomGenerator == null
            || roomGenerator.GeneratedMap == null
            || roomGenerator.GeneratedMap.Count == 0)
        {
            return;
        }

        Vector2 panelSize = panelReferenceSize;
        Vector2 contentSize = new Vector2(
            Mathf.Max(1f, panelSize.x - panelPadding * 2f),
            Mathf.Max(1f, panelSize.y - panelPadding * 2f));

        if (!TryCalculateMapLayout(contentSize, out Dictionary<Vector2Int, Vector2> markerPositions))
            return;

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;
        Gizmos.matrix = transform.localToWorldMatrix
            * Matrix4x4.TRS(
                scenePreviewPosition,
                Quaternion.Euler(scenePreviewRotation),
                Vector3.one * scenePreviewScale);

        DrawGizmoRect(panelSize, Vector2.zero, 0f, panelColor);
        Gizmos.matrix *= Matrix4x4.Scale(new Vector3(1.5f, 0.75f, 1f))
            * Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, 45f));
        DrawGizmoGrid(contentSize);

        DrawGizmoConnections(markerPositions);

        foreach (KeyValuePair<Vector2Int, GeneratedRoomData> pair in roomGenerator.GeneratedMap)
        {
            Vector2Int gridPosition = pair.Value.GridPosition;
            bool isCurrent = roomNavigator != null
                && roomNavigator.IsInitialized
                && gridPosition == roomNavigator.CurrentGridPosition;
            float size = isCurrent ? markerSize + 2f : markerSize;
            DrawGizmoRect(
                Vector2.one * (size + (isCurrent
                    ? currentRoomOutlineThickness
                    : roomOutlineThickness) * 2f),
                markerPositions[gridPosition],
                0.14f,
                isCurrent ? currentRoomOutlineColor : roomOutlineColor);
            DrawGizmoRect(
                Vector2.one * size,
                markerPositions[gridPosition],
                0.16f,
                pair.Value.IsBossRoom ? bossRoomColor : roomColor);
        }

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }

    private void OnValidate()
    {
        SanitizeConfiguration();
        previewDirty = true;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
            UnityEditor.SceneView.RepaintAll();
        }
#endif
    }

    #endregion

    #region Canvas Setup

    private void DrawGizmoGrid(Vector2 mapSize)
    {
        for (float x = -mapSize.x * 0.5f; x <= mapSize.x * 0.5f; x += gridSpacing)
            DrawGizmoRect(new Vector2(1f, mapSize.y), new Vector2(x, 0f), 0.02f, gridColor);

        for (float y = -mapSize.y * 0.5f; y <= mapSize.y * 0.5f; y += gridSpacing)
            DrawGizmoRect(new Vector2(mapSize.x, 1f), new Vector2(0f, y), 0.02f, gridColor);
    }

    private void DrawGizmoConnections(Dictionary<Vector2Int, Vector2> markerPositions)
    {
        HashSet<ConnectionKey> drawnConnections = new HashSet<ConnectionKey>();

        foreach (KeyValuePair<Vector2Int, GeneratedRoomData> pair in roomGenerator.GeneratedMap)
        {
            Vector2Int gridPosition = pair.Value.GridPosition;

            foreach (RoomDoors door in DoorDirections)
            {
                if ((pair.Value.ConnectedDoors & door) == 0)
                    continue;

                Vector2Int targetGridPosition = gridPosition + roomGenerator.GetGridOffset(door);

                if (targetGridPosition == gridPosition
                    || !markerPositions.TryGetValue(targetGridPosition, out Vector2 targetPosition))
                {
                    continue;
                }

                ConnectionKey connection = new ConnectionKey(gridPosition, targetGridPosition);

                if (!drawnConnections.Add(connection))
                    continue;

                DrawGizmoLine(markerPositions[gridPosition], targetPosition, connectorThickness, 0.08f, connectorColor);
            }
        }
    }

    private void DrawGizmoLine(Vector2 start, Vector2 end, float thickness, float depth, Color color)
    {
        Vector2 delta = end - start;
        Matrix4x4 previousMatrix = Gizmos.matrix;
        Gizmos.matrix *= Matrix4x4.TRS(
            new Vector3((start.x + end.x) * 0.5f, (start.y + end.y) * 0.5f, depth),
            Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg),
            Vector3.one);
        Gizmos.color = color;
        Gizmos.DrawCube(Vector3.zero, new Vector3(delta.magnitude, thickness, 0.01f));
        Gizmos.matrix = previousMatrix;
    }

    private void DrawGizmoRect(Vector2 size, Vector2 position, float depth, Color color)
    {
        Matrix4x4 previousMatrix = Gizmos.matrix;
        Gizmos.matrix *= Matrix4x4.Translate(new Vector3(position.x, position.y, depth));
        Gizmos.color = color;
        Gizmos.DrawCube(Vector3.zero, new Vector3(size.x, size.y, 0.01f));
        Gizmos.matrix = previousMatrix;
    }

    private void SanitizeConfiguration()
    {
        panelReferenceSize.x = Mathf.Max(1f, panelReferenceSize.x);
        panelReferenceSize.y = Mathf.Max(1f, panelReferenceSize.y);
        screenMargin = Mathf.Max(0f, screenMargin);
        panelPadding = Mathf.Max(1f, panelPadding);
        markerSize = Mathf.Max(1f, markerSize);
        connectorThickness = Mathf.Max(0.5f, connectorThickness);
        maxCellSize = Mathf.Max(1f, maxCellSize);
        gridSpacing = Mathf.Max(1f, gridSpacing);
        currentRoomOutlineThickness = Mathf.Max(0f, currentRoomOutlineThickness);
        roomOutlineThickness = Mathf.Max(0f, roomOutlineThickness);
        scenePreviewScale = Mathf.Max(0.0001f, scenePreviewScale);
    }

    private void RebuildScenePreview()
    {
        if (Application.isPlaying)
            return;

        previewDirty = false;
        DestroyCanvas();

        if (!showScenePreview)
            return;

        CreateCanvas(true);
        SetMapVisible(true);
        mapBuilt = BuildMinimap();
    }

    private void CreateCanvas(bool scenePreview)
    {
        CreateWhiteSprite();

        GameObject canvasObject = new GameObject(
            "RoomMinimapCanvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        minimapCanvas = canvasObject.GetComponent<Canvas>();
        minimapCanvas.renderMode = scenePreview
            ? RenderMode.WorldSpace
            : RenderMode.ScreenSpaceOverlay;
        minimapCanvas.sortingOrder = 100;

        if (scenePreview)
        {
            canvasObject.transform.SetParent(roomGenerator.transform, false);
            canvasObject.transform.localPosition = scenePreviewPosition;
            canvasObject.transform.localEulerAngles = scenePreviewRotation;
            canvasObject.transform.localScale = Vector3.one * scenePreviewScale;
        }

        canvasObject.hideFlags = HideFlags.HideAndDontSave;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = scenePreview
            ? CanvasScaler.ScaleMode.ConstantPixelSize
            : CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panelObject = new GameObject(
            "RoomMinimapPanel",
            typeof(RectTransform),
            typeof(Image));
        panel = panelObject.GetComponent<RectTransform>();
        panel.SetParent(minimapCanvas.transform, false);
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);

        float maxPanelWidth = 1920f - screenMargin * 2f;
        float maxPanelHeight = 1080f - screenMargin * 2f;
        Vector2 panelSize = scenePreview
            ? panelReferenceSize
            : new Vector2(
                Mathf.Min(panelReferenceSize.x, maxPanelWidth),
                Mathf.Min(panelReferenceSize.y, maxPanelHeight));
        panel.sizeDelta = panelSize;
        panel.anchoredPosition = Vector2.zero;

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.sprite = whiteSprite;
        panelImage.color = panelColor;
        panelImage.raycastTarget = false;

        Vector2 contentSize = new Vector2(
            Mathf.Max(1f, panelSize.x - panelPadding * 2f),
            Mathf.Max(1f, panelSize.y - panelPadding * 2f));

        RectTransform squashRoot = new GameObject("RoomMinimapSquash", typeof(RectTransform))
            .GetComponent<RectTransform>();
        squashRoot.SetParent(panel, false);
        squashRoot.anchorMin = new Vector2(0.5f, 0.5f);
        squashRoot.anchorMax = new Vector2(0.5f, 0.5f);
        squashRoot.pivot = new Vector2(0.5f, 0.5f);
        squashRoot.sizeDelta = contentSize;
        squashRoot.anchoredPosition = Vector2.zero;
        squashRoot.localScale = new Vector3(1.5f, 0.75f, 1f);

        RectTransform rotationRoot = new GameObject("RoomMinimapRotation", typeof(RectTransform))
            .GetComponent<RectTransform>();
        rotationRoot.SetParent(squashRoot, false);
        rotationRoot.anchorMin = new Vector2(0.5f, 0.5f);
        rotationRoot.anchorMax = new Vector2(0.5f, 0.5f);
        rotationRoot.pivot = new Vector2(0.5f, 0.5f);
        rotationRoot.sizeDelta = contentSize;
        rotationRoot.anchoredPosition = Vector2.zero;
        rotationRoot.localRotation = Quaternion.Euler(0f, 0f, 45f);

        GameObject contentObject = new GameObject("RoomMinimapContent", typeof(RectTransform));
        contentRoot = contentObject.GetComponent<RectTransform>();
        contentRoot.SetParent(rotationRoot, false);
        contentRoot.anchorMin = new Vector2(0.5f, 0.5f);
        contentRoot.anchorMax = new Vector2(0.5f, 0.5f);
        contentRoot.pivot = new Vector2(0.5f, 0.5f);
        contentRoot.sizeDelta = contentSize;
        contentRoot.anchoredPosition = Vector2.zero;

        CreateGrid(contentSize.x, contentSize.y, Vector2.zero);
    }

    private void DestroyCanvas()
    {
        if (minimapCanvas != null)
            DestroyOwnedObject(minimapCanvas.gameObject);

        minimapCanvas = null;
        panel = null;
        contentRoot = null;

        if (whiteSprite != null)
            DestroyOwnedObject(whiteSprite);

        if (whiteTexture != null)
            DestroyOwnedObject(whiteTexture);

        whiteSprite = null;
        whiteTexture = null;
        mapBuilt = false;
        markerElements.Clear();
        markerOutlines.Clear();
        hasCurrentMarker = false;
    }

    private void DestroyOwnedObject(Object target)
    {
        if (target == null)
            return;

        if (Application.isPlaying)
            Destroy(target);
        else
            DestroyImmediate(target);
    }

    private void CreateGrid(float mapWidth, float mapHeight, Vector2 mapCenter)
    {
        float left = -mapWidth * 0.5f;
        float right = mapWidth * 0.5f;
        float bottom = mapCenter.y - mapHeight * 0.5f;
        float top = mapCenter.y + mapHeight * 0.5f;

        for (float x = left; x <= right; x += gridSpacing)
            CreateBar("RoomMinimapGridVertical", new Vector2(1f, mapHeight), new Vector2(x, mapCenter.y), gridColor);

        for (float y = bottom; y <= top; y += gridSpacing)
            CreateBar("RoomMinimapGridHorizontal", new Vector2(mapWidth, 1f), new Vector2(0f, y), gridColor);
    }

    private RectTransform CreateBar(string elementName, Vector2 size, Vector2 position, Color color)
    {
        RectTransform bar = CreateUiElement(elementName);
        bar.sizeDelta = size;
        bar.anchoredPosition = position;
        bar.GetComponent<Image>().color = color;
        return bar;
    }

    private void SetMapVisible(bool visible)
    {
        mapVisible = visible;

        if (panel != null)
            panel.gameObject.SetActive(visible);
    }

    private void CreateWhiteSprite()
    {
        whiteTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        whiteTexture.SetPixel(0, 0, Color.white);
        whiteTexture.Apply();

        whiteSprite = Sprite.Create(
            whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f),
            1f);
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
    }

    #endregion

    #region Minimap Drawing

    private bool BuildMinimap()
    {
        if (roomGenerator.GeneratedMap == null || roomGenerator.GeneratedMap.Count == 0)
            return false;

        ClearMapContent();

        if (!TryCalculateMapLayout(contentRoot.rect.size, out Dictionary<Vector2Int, Vector2> markerPositions))
            return false;

        DrawConnections(markerPositions);

        foreach (KeyValuePair<Vector2Int, GeneratedRoomData> pair in roomGenerator.GeneratedMap)
        {
            Vector2Int gridPosition = pair.Value.GridPosition;
            DrawMarker(gridPosition, markerPositions[gridPosition], pair.Value.IsBossRoom);
        }

        UpdateCurrentMarker();

        return true;
    }

    private bool TryCalculateMapLayout(
        Vector2 mapSize,
        out Dictionary<Vector2Int, Vector2> markerPositions)
    {
        markerPositions = new Dictionary<Vector2Int, Vector2>();

        if (roomGenerator.GeneratedMap == null || roomGenerator.GeneratedMap.Count == 0)
            return false;

        GetGridBounds(out Vector2Int minimum, out Vector2Int maximum);

        float contentWidth = Mathf.Max(1f, mapSize.x);
        float contentHeight = Mathf.Max(1f, mapSize.y);
        int spanX = Mathf.Max(1, maximum.x - minimum.x);
        int spanY = Mathf.Max(1, maximum.y - minimum.y);
        float cellSize = Mathf.Min(
            Mathf.Max(1f, maxCellSize),
            contentWidth / spanX,
            contentHeight / spanY);
        Vector2 center = new Vector2(
            (minimum.x + maximum.x) * 0.5f,
            (minimum.y + maximum.y) * 0.5f);

        foreach (KeyValuePair<Vector2Int, GeneratedRoomData> pair in roomGenerator.GeneratedMap)
        {
            Vector2Int gridPosition = pair.Value.GridPosition;
            markerPositions[gridPosition] = (gridPosition - center) * cellSize;
        }

        return true;
    }

    private void GetGridBounds(out Vector2Int minimum, out Vector2Int maximum)
    {
        bool hasBounds = false;
        minimum = Vector2Int.zero;
        maximum = Vector2Int.zero;

        foreach (GeneratedRoomData room in roomGenerator.GeneratedMap.Values)
        {
            if (!hasBounds)
            {
                minimum = room.GridPosition;
                maximum = room.GridPosition;
                hasBounds = true;
                continue;
            }

            minimum.x = Mathf.Min(minimum.x, room.GridPosition.x);
            minimum.y = Mathf.Min(minimum.y, room.GridPosition.y);
            maximum.x = Mathf.Max(maximum.x, room.GridPosition.x);
            maximum.y = Mathf.Max(maximum.y, room.GridPosition.y);
        }
    }

    private void DrawConnections(Dictionary<Vector2Int, Vector2> markerPositions)
    {
        HashSet<ConnectionKey> drawnConnections = new HashSet<ConnectionKey>();

        foreach (KeyValuePair<Vector2Int, GeneratedRoomData> pair in roomGenerator.GeneratedMap)
        {
            Vector2Int gridPosition = pair.Value.GridPosition;

            foreach (RoomDoors door in DoorDirections)
            {
                if ((pair.Value.ConnectedDoors & door) == 0)
                    continue;

                Vector2Int targetGridPosition = gridPosition + roomGenerator.GetGridOffset(door);

                if (targetGridPosition == gridPosition
                    || !markerPositions.TryGetValue(targetGridPosition, out Vector2 targetPosition))
                {
                    continue;
                }

                ConnectionKey connection = new ConnectionKey(gridPosition, targetGridPosition);

                if (!drawnConnections.Add(connection))
                    continue;

                CreateLine(markerPositions[gridPosition], targetPosition);
            }
        }

    }

    private void DrawMarker(Vector2Int gridPosition, Vector2 position, bool isBossRoom)
    {
        RectTransform marker = CreateUiElement($"RoomMarker_{gridPosition.x}_{gridPosition.y}");
        marker.sizeDelta = Vector2.one * markerSize;
        marker.anchoredPosition = position;

        Image image = marker.GetComponent<Image>();
        image.color = isBossRoom ? bossRoomColor : roomColor;

        Outline markerOutline = marker.gameObject.AddComponent<Outline>();
        markerOutline.effectColor = roomOutlineColor;
        markerOutline.effectDistance = Vector2.one * roomOutlineThickness;
        markerOutline.useGraphicAlpha = false;

        markerElements[gridPosition] = marker;
        markerOutlines[gridPosition] = markerOutline;
    }

    private void UpdateCurrentMarker()
    {
        bool hasNextMarker = roomNavigator != null
            && roomNavigator.IsInitialized
            && markerElements.ContainsKey(roomNavigator.CurrentGridPosition);

        if (hasCurrentMarker && (!hasNextMarker || currentMarkerPosition != roomNavigator.CurrentGridPosition))
            SetMarkerStyle(currentMarkerPosition, false);

        if (hasNextMarker)
        {
            currentMarkerPosition = roomNavigator.CurrentGridPosition;
            SetMarkerStyle(currentMarkerPosition, true);
        }

        hasCurrentMarker = hasNextMarker;
    }

    private void SetMarkerStyle(Vector2Int gridPosition, bool isCurrent)
    {
        if (!markerElements.TryGetValue(gridPosition, out RectTransform marker)
            || !markerOutlines.TryGetValue(gridPosition, out Outline markerOutline))
        {
            return;
        }

        marker.sizeDelta = Vector2.one * (isCurrent ? markerSize + 2f : markerSize);
        markerOutline.effectColor = isCurrent
            ? currentRoomOutlineColor
            : roomOutlineColor;
        markerOutline.effectDistance = isCurrent
            ? Vector2.one * currentRoomOutlineThickness
            : Vector2.one * roomOutlineThickness;
    }

    private void CreateLine(Vector2 start, Vector2 end)
    {
        Vector2 delta = end - start;

        RectTransform line = CreateUiElement("RoomConnection");
        line.sizeDelta = new Vector2(delta.magnitude, connectorThickness);
        line.anchoredPosition = (start + end) * 0.5f;
        line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        line.GetComponent<Image>().color = connectorColor;
    }

    private RectTransform CreateUiElement(string elementName)
    {
        GameObject element = new GameObject(elementName, typeof(RectTransform), typeof(Image));
        RectTransform rectTransform = element.GetComponent<RectTransform>();
        rectTransform.SetParent(contentRoot, false);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        Image image = element.GetComponent<Image>();
        image.sprite = whiteSprite;
        image.raycastTarget = false;
        return rectTransform;
    }

    private void ClearMapContent()
    {
        markerElements.Clear();
        markerOutlines.Clear();
        hasCurrentMarker = false;

        for (int index = contentRoot.childCount - 1; index >= 0; index--)
        {
            string elementName = contentRoot.GetChild(index).name;

            if (elementName.StartsWith("RoomMinimapGrid"))
            {
                continue;
            }

            DestroyOwnedObject(contentRoot.GetChild(index).gameObject);
        }
    }

    private static int CompareGridPositions(Vector2Int left, Vector2Int right)
    {
        if (left.x != right.x)
            return left.x.CompareTo(right.x);

        return left.y.CompareTo(right.y);
    }

    #endregion
}
