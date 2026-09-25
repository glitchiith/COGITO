using UnityEngine;

public class ThrowableController : MonoBehaviour
{
    [SerializeField] private HotbarManager hotbarManager;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private int arcResolution = 30;
    [SerializeField] private float timeStep = 0.1f;
    [SerializeField] private float throwAngle = 3f;
    private float currentRange = 10f;
    [SerializeField] private float rangeScrollSpeed = 2f;
    private bool isAiming = false;
    private ThrowableData currentThrowable;

    void Start()
    {
        if (hotbarManager == null)
        {
            Debug.LogWarning("[ThrowableController] HotbarManager not assigned!");
            return;
        }

        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.enabled = false;

        hotbarManager.OnSelectedSlotChanged += CancelAim;
    }
    public void StartAiming()
    {
        HotbarSlot slot = hotbarManager.GetSlot(hotbarManager.SelectedSlot);
        if (slot == null || !slot.ContainsThrowable()) return;

        currentThrowable = slot.throwable;
        isAiming = true;
        lineRenderer.enabled = true;
        currentRange = currentThrowable.MaxRange / 2f;
    }

    public void ReleaseThrow()
    {
        if (!isAiming) return;

        HotbarSlot slot = hotbarManager.GetSlot(hotbarManager.SelectedSlot);
        if (slot == null || !slot.ContainsThrowable())
        {
            CancelAim();
            return;
        }

        Throw(slot);
    }

void Update()
{
    if (!isAiming)
        return;

    if (currentThrowable == null)
    {
        CancelAim();
        return;
    }

    float mouseY = Input.GetAxis("Mouse Y");

    currentRange += mouseY * rangeScrollSpeed;

    currentRange = Mathf.Clamp(
        currentRange,
        2f,
        currentThrowable.MaxRange
    );

    if (currentThrowable.IsArcThrow)
        DrawArc();
    else
        DrawStraightLine();
}

    private void CancelAim()
    {
        isAiming = false;
        lineRenderer.enabled = false;
        currentThrowable = null;
    }

    private void DrawArc()
    {
        // start from slightly above and in front of player
        Vector3 startPos = transform.position + transform.up * 1.5f + transform.forward * 0.5f;    

        Vector3 velocity = transform.forward * currentRange / (arcResolution * timeStep) +transform.up * throwAngle;            

        lineRenderer.positionCount = arcResolution;

        for (int i = 0; i < arcResolution; i++)
        {
            float t = i * timeStep;
            Vector3 point = startPos + velocity * t + 0.5f * Physics.gravity * currentThrowable.GravityMultiplier * t * t;
            lineRenderer.SetPosition(i, point);
        }
    }
    private void DrawStraightLine()
    {
        Vector3 aimDirection = transform.forward;
        aimDirection.y = 0f;
        aimDirection.Normalize();

        Vector3 startPos = transform.position +
                           transform.up * 1.5f;

        Vector3 endPos = startPos + aimDirection * currentRange;

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
    }

    private void Throw(HotbarSlot slot)
    {
        if (currentThrowable == null)
        {
            Debug.LogWarning("[ThrowableController] currentThrowable is null!");
            return;
        }

        if (currentThrowable.Prefab == null)
        {
            Debug.LogWarning("[ThrowableController] Prefab not assigned!");
            return;
        }

        Vector3 spawnPos = transform.position + transform.up * 1.5f + transform.forward * 2f;

        Quaternion rotation =
            transform.rotation *
            Quaternion.Euler(currentThrowable.RotationOffset);

        GameObject thrown = Instantiate(
            currentThrowable.Prefab,
            spawnPos,
            rotation
        );

        if (thrown != null)
        {
            Debug.Log($"[ThrowableController] Spawned {thrown.name} at {spawnPos}");
        }
        else
        {
            Debug.LogWarning("[ThrowableController] Failed to spawn throwable!");
            return;
        }

        Rigidbody rb = thrown.GetComponent<Rigidbody>();
        Vector3 aimDirection = transform.forward;

        if (rb != null)
        {
            if (currentThrowable.IsArcThrow)
            {
                float speed = currentRange / (arcResolution * timeStep);
                rb.linearVelocity = aimDirection * speed + transform.up * throwAngle;
            }
            else
            {
                rb.linearVelocity = aimDirection * currentThrowable.InitialVelocity;
                rb.useGravity = false;
            }
        }

        slot.throwableQuantity--;
        if (slot.throwableQuantity <= 0)
            slot.Clear();

        string thrownName = currentThrowable.ThrowableName;

        CancelAim();

        // notify AFTER cancel
        hotbarManager.NotifyHotbarChanged();

        Debug.Log($"[ThrowableController] Threw {thrownName}");
    }

}