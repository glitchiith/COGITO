using UnityEngine;

public class ScrapFloat : MonoBehaviour
{
    public float groundOffset = 0.35f;
    public float floatHeight = 0.1f;
    public float floatSpeed = 2f;
    public float rotationSpeed = 60f;
    public float raycastDistance = 10f;

    public LayerMask groundLayer;
    public int scrapVal = 1;
    private Rigidbody rb;
    private float groundY;
    private bool isFloating = false;
    public float launchSpeed = 10f;
    bool died = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = new Vector3(Random.value, 2, Random.value) * launchSpeed;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, raycastDistance, groundLayer))
        {
            groundY = hit.point.y;

            // Debug.Log($"[ScrapFloat] Ground HIT: {hit.collider.gameObject.name}");
            // Debug.Log($"[ScrapFloat] Ground Y: {groundY}");
        }
        else
        {
            //Debug.LogWarning($"[ScrapFloat] No Ground detected below {gameObject.name}!");
        }
    }

    void Update()
    {
        if (died) return;
        if (!isFloating)
        {
            CheckGroundDistance();
            return;
        }

        float newY = groundY + groundOffset +
                     Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    void CheckGroundDistance()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, raycastDistance, groundLayer))
        {
            groundY = hit.point.y;

            float distanceToGround = transform.position.y - groundY;

            if (distanceToGround <= groundOffset)
            {
                StartFloating();
            }
        }
    }

    void StartFloating()
    {
        isFloating = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        //rb.isKinematic = true;

        //Debug.Log($"[ScrapFloat] {gameObject.name} reached ground → FLOAT");
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * raycastDistance);
    }
    void OnTriggerEnter(Collider other)
    {
        if (died) return;
        if (other.TryGetComponent(out PlayerScript ps))
        {
            died = true;
            ps.addScrap(scrapVal);
            Destroy(gameObject);
        }
    }
}