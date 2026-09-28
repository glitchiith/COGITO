using UnityEngine;
using System.Collections.Generic;

public class AcidPoolZone : MonoBehaviour
{
    public float Damage = 10f;           // damage per tick
    public float TickRate = 0.5f;        // damage every 0.5 seconds
    public float Duration = 8f;          // pool lasts 8 seconds
    public float Radius = 3f;            // area size

    private float tickTimer = 0f;
    private float durationTimer = 0f;
    private ParticleSystem[] visuals;
    private bool dissipating;
    private readonly HashSet<int> creditedEnemies = new HashSet<int>();
    private bool creditedUse;

    private void Awake()
    {
        visuals = GetComponentsInChildren<ParticleSystem>(true);
    }

    void Update()
    {
        if (dissipating)
        {
            foreach (ParticleSystem visual in visuals)
            {
                if (visual != null && visual.IsAlive(true))
                    return;
            }

            Destroy(gameObject);
            return;
        }

        // count down duration
        durationTimer += Time.deltaTime;
        if (durationTimer >= Duration)
        {
            dissipating = true;
            foreach (ParticleSystem visual in visuals)
            {
                if (visual != null)
                    visual.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            return;
        }

        // damage tick
        tickTimer += Time.deltaTime;
        if (tickTimer >= TickRate)
        {
            tickTimer = 0f;
            DamageEnemiesInZone();
        }
    }

    private void DamageEnemiesInZone()
    {
        HashSet<int> damagedThisTick = new HashSet<int>();
        foreach (Collider hit in Physics.OverlapSphere(transform.position, Radius))
        {
            EnemyHealthScript health = hit.GetComponentInParent<EnemyHealthScript>();
            if (health == null || health.IsDead)
                continue;

            IEnemyHealth enemy = health.GetComponentInParent<IEnemyHealth>();
            MonoBehaviour owner = enemy as MonoBehaviour;
            int id = owner != null ? owner.GetInstanceID() : health.GetInstanceID();
            if (!damagedThisTick.Add(id))
                continue;

            health.TakeDamage(Damage, creditedEnemies.Add(id));
            if (!creditedUse)
            {
                creditedUse = true;
                ScoreManager.Instance?.RegisterEffectiveConsumableUse();
            }
        }
    }

    private void OnDrawGizmos()
    {
        // visualize acid zone in scene view
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}
