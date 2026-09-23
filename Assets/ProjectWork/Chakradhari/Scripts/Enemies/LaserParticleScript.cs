using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class LaserParticleScript : MonoBehaviour
{
    ParticleSystem ps;
    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
    public void StartAfterDelay(float delay)
    {
        Invoke(nameof(StartParticles), delay);
    }
    void StartParticles()
    {
        ps.Play();
        
    }
    public void StopParticles()
    {
        ps.Stop();
    }
}
