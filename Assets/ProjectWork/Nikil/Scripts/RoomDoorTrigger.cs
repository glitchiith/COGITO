using System.Collections;
using UnityEngine;

public sealed class RoomDoorTrigger : MonoBehaviour
{
    [SerializeField] private RoomDoors door;

    private Room room;
    private RoomNavigator roomNavigator;
    private bool playerInside;
    private bool navigationStarted;
    private bool holdComplete;
    private Coroutine holdCoroutine;

    private void Awake()
    {
        room = GetComponentInParent<Room>();
        roomNavigator = FindFirstObjectByType<RoomNavigator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            navigationStarted = false;
            holdComplete = false;

            if (holdCoroutine == null)
                holdCoroutine = StartCoroutine(WaitForHoldDuration());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        holdComplete = false;

        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
            holdCoroutine = null;
        }
    }

    private bool TryStartNavigation()
    {
        if (!playerInside
            || !holdComplete
            || navigationStarted
            || room == null
            || !room.HasDoors(door)
            || (room.UnlockedDoors & door) == 0
            || roomNavigator == null)
        {
            return false;
        }

        navigationStarted = roomNavigator.TryNavigate(door);

        if (navigationStarted)
            holdComplete = false;

        return navigationStarted;
    }

    private void OnDisable()
    {
        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
            holdCoroutine = null;
        }

        playerInside = false;
        navigationStarted = false;
        holdComplete = false;
    }

    private IEnumerator WaitForHoldDuration()
    {
        const float holdDuration = 0.4f;
        float elapsed = 0f;

        while (playerInside && elapsed < holdDuration)
        {
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        holdCoroutine = null;

        if (!playerInside)
            yield break;

        holdComplete = true;

        if (!TryStartNavigation() && playerInside)
        {
            holdComplete = false;
            holdCoroutine = StartCoroutine(WaitForHoldDuration());
        }
    }
}
