using UnityEngine;

public class Boss1BodyScript : MonoBehaviour
{
    public Boss1Script bs;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(10f, true);
        }
    }
    public void SetPlayerAsDestination()
    {
        if (bs.currentState.state == Boss1State.Roll)
        {
            bs.SetPlayerAsDestination();
        }
    }
}

