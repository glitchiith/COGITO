using System;
using System.Collections;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

#region Enums

public enum RoomType
{
    DEADEND,
    CORNER,
    CORRIDOR,
    T_SHAPE,
    JUNCTION,
}

[Flags]
public enum RoomDoors
{
    None = 0,
    North = 1 << 0,
    South = 1 << 1,
    East = 1 << 2,
    West = 1 << 3
}

#endregion

public class Room : MonoBehaviour
{
    #region References

    [Header("References")]
    [SerializeField] private BoxCollider roomCollider;

    [Header("Door Configuration")]
    [SerializeField] private RoomDoors roomDoors = RoomDoors.None;
    private RoomDoors unlockedDoors = RoomDoors.None;

    [Header("Door References")]
    [SerializeField] private Transform northDoor;
    [SerializeField] private Transform southDoor;
    [SerializeField] private Transform eastDoor;
    [SerializeField] private Transform westDoor;

    [Header("Door Block References")]
    [SerializeField] private Transform northDoorBlock;
    [SerializeField] private Transform southDoorBlock;
    [SerializeField] private Transform eastDoorBlock;
    [SerializeField] private Transform westDoorBlock;

    [Header("Lock Visuals")]
    [SerializeField] private Renderer[] lockVisualRenderers;
    [SerializeField] private Material lockedMaterial;
    [SerializeField] private Material unlockedMaterial;
    [SerializeField, Min(0f)] private float materialTransitionDuration = 0.5f;

    private Material transitionMaterial;
    private Coroutine materialTransition;
    private float materialBlend;
    private bool isLocked = true;

    public RoomDoors UnlockedDoors => unlockedDoors;
    public bool IsLocked => isLocked;

    #endregion

    #region Door Calculations

    public RoomDoors GetDoors()
    {
        return roomDoors;
    }

    public void SetDoorState(RoomDoors doors, RoomDoors unlocked)
    {
        SetDoorState(doors, unlocked, false);
    }

    public void SetDoorState(RoomDoors doors, RoomDoors unlocked, bool locked)
    {
        bool lockStateChanged = isLocked != locked;
        roomDoors = doors;
        unlockedDoors = locked ? RoomDoors.None : unlocked & roomDoors;
        isLocked = locked;
        ApplyDoorConfiguration();

        if (Application.isPlaying && lockStateChanged)
            TransitionLockMaterials(locked);
    }

    public void ApplyDoorConfiguration()
    {
        if (!Application.isPlaying)
        {
            unlockedDoors = roomDoors;
            isLocked = false;
        }

        SetDoorState(RoomDoors.North, northDoor, northDoorBlock);
        SetDoorState(RoomDoors.South, southDoor, southDoorBlock);
        SetDoorState(RoomDoors.East, eastDoor, eastDoorBlock);
        SetDoorState(RoomDoors.West, westDoor, westDoorBlock);
    }

    private void SetDoorState(RoomDoors door, Transform doorReference, Transform doorBlockReference)
    {
        bool hasDoor = HasDoors(door);
        bool isUnlocked = (unlockedDoors & door) != 0;
        bool isOpen = hasDoor && isUnlocked;

        if (doorReference != null)
        {
            doorReference.gameObject.SetActive(hasDoor);

            Renderer doorRenderer = doorReference.GetComponent<Renderer>();
            if (doorRenderer != null
                && (lockVisualRenderers == null || Array.IndexOf(lockVisualRenderers, doorRenderer) < 0))
            {
                doorRenderer.enabled = isOpen;
            }

            BoxCollider doorCollider = doorReference.GetComponent<BoxCollider>();
            if (doorCollider != null)
            {
                doorCollider.isTrigger = isOpen;
                doorCollider.enabled = isOpen;
            }

            RoomDoorTrigger[] doorTriggers = doorReference.GetComponentsInChildren<RoomDoorTrigger>(true);
            foreach (RoomDoorTrigger doorTrigger in doorTriggers)
            {
                doorTrigger.enabled = isOpen;

                Collider triggerCollider = doorTrigger.GetComponent<Collider>();
                if (triggerCollider != null)
                    triggerCollider.enabled = isOpen;
            }
        }

        if (doorBlockReference != null)
            doorBlockReference.gameObject.SetActive(!isOpen);
    }

    public bool HasDoors(RoomDoors door)
    {
        return (GetDoors() & door) != 0;
    }

    public static RoomDoors Opposite(RoomDoors door)
    {
        return door switch
        {
            RoomDoors.North => RoomDoors.South,
            RoomDoors.South => RoomDoors.North,
            RoomDoors.East => RoomDoors.West,
            RoomDoors.West => RoomDoors.East,
            _ => RoomDoors.None
        };
    }

    #endregion

    #region Room Calculations

    public RoomType GetRoomType()
    {
        return GetRoomType(roomDoors);
    }

    public static RoomType GetRoomType(RoomDoors doors)
    {
        int count = 0;
        if ((doors & RoomDoors.North) != 0) count++;
        if ((doors & RoomDoors.South) != 0) count++;
        if ((doors & RoomDoors.East) != 0) count++;
        if ((doors & RoomDoors.West) != 0) count++;

        return count switch
        {
            1 => RoomType.DEADEND,
            2 => IsStraight(doors) ? RoomType.CORRIDOR : RoomType.CORNER,
            3 => RoomType.T_SHAPE,
            4 => RoomType.JUNCTION,
            _ => throw new SystemException(
                $"Invalid Room, has {count} doors. should have 1-4 doors only."
                )
        };
    }

    public float GetSpawnWeight()
    {
        return GetSpawnWeight(GetRoomType());
    }

    public static float GetSpawnWeight(RoomType roomType)
    {
        return roomType switch
        {
            RoomType.DEADEND => 0.4f,
            RoomType.CORNER => 0.4f,
            RoomType.CORRIDOR => 0.45f,
            RoomType.T_SHAPE => 0.3f,
            RoomType.JUNCTION => 0.25f,
            _ => 0.0f
        };
    }

    private static bool IsStraight(RoomDoors doors)
    {
        return doors == (RoomDoors.North | RoomDoors.South)
        || doors == (RoomDoors.East | RoomDoors.West);
    }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        unlockedDoors = RoomDoors.None;
        isLocked = true;
        materialBlend = 0f;
        ApplyDoorConfiguration();
        ApplyLockMaterial(lockedMaterial);
    }

    private void TransitionLockMaterials(bool locked)
    {
        Material targetMaterial = locked ? lockedMaterial : unlockedMaterial;
        if (targetMaterial == null)
            return;

        if (materialTransition != null)
            StopCoroutine(materialTransition);

        if (materialTransitionDuration <= 0f
            || lockedMaterial == null
            || unlockedMaterial == null
            || lockedMaterial.shader != unlockedMaterial.shader)
        {
            materialBlend = locked ? 0f : 1f;
            ApplyLockMaterial(targetMaterial);
            materialTransition = null;
            return;
        }

        if (transitionMaterial == null)
        {
            transitionMaterial = new Material(unlockedMaterial)
            {
                hideFlags = HideFlags.HideAndDontSave
            };

            if (lockedMaterial.IsKeywordEnabled("_EMISSION")
                || unlockedMaterial.IsKeywordEnabled("_EMISSION"))
            {
                transitionMaterial.EnableKeyword("_EMISSION");
            }
        }

        UpdateTransitionMaterial(materialBlend);
        ApplyLockMaterial(transitionMaterial);
        materialTransition = StartCoroutine(AnimateLockMaterials(locked));
    }

    private IEnumerator AnimateLockMaterials(bool locked)
    {
        float elapsed = 0f;
        float startBlend = materialBlend;
        float targetBlend = locked ? 0f : 1f;
        while (elapsed < materialTransitionDuration)
        {
            float progress = elapsed / materialTransitionDuration;
            materialBlend = Mathf.Lerp(startBlend, targetBlend, progress);
            UpdateTransitionMaterial(materialBlend);

            elapsed += Time.deltaTime;
            yield return null;
        }

        materialBlend = targetBlend;
        UpdateTransitionMaterial(materialBlend);
        ApplyLockMaterial(locked ? lockedMaterial : unlockedMaterial);
        materialTransition = null;
    }

    private void UpdateTransitionMaterial(float blend)
    {
        transitionMaterial.Lerp(lockedMaterial, unlockedMaterial, blend);

        if (!transitionMaterial.HasProperty("_EmissionColor"))
            return;

        Color lockedEmission = lockedMaterial.IsKeywordEnabled("_EMISSION")
            ? lockedMaterial.GetColor("_EmissionColor")
            : Color.black;
        Color unlockedEmission = unlockedMaterial.IsKeywordEnabled("_EMISSION")
            ? unlockedMaterial.GetColor("_EmissionColor")
            : Color.black;

        transitionMaterial.SetColor(
            "_EmissionColor",
            Color.Lerp(lockedEmission, unlockedEmission, blend));
    }

    private void ApplyLockMaterial(Material material)
    {
        if (material == null || lockVisualRenderers == null)
            return;

        foreach (Renderer renderer in lockVisualRenderers)
        {
            if (renderer == null)
                continue;

            Material[] materials = renderer.sharedMaterials;
            if (materials.Length == 0)
            {
                renderer.sharedMaterial = material;
                continue;
            }

            for (int i = 0; i < materials.Length; i++)
                materials[i] = material;

            renderer.sharedMaterials = materials;
        }
    }

    private void OnDestroy()
    {
        if (transitionMaterial != null)
            Destroy(transitionMaterial);
    }

#if UNITY_EDITOR
    private bool doorConfigurationApplyScheduled;

    private void OnValidate()
    {
        if (doorConfigurationApplyScheduled)
            return;

        doorConfigurationApplyScheduled = true;
        EditorApplication.delayCall += ApplyDoorConfigurationAfterValidation;
    }

    private void ApplyDoorConfigurationAfterValidation()
    {
        doorConfigurationApplyScheduled = false;

        if (this == null)
            return;

        ApplyDoorConfiguration();
    }
#endif

    #endregion
}
