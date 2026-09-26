using System.Collections.Generic;
using UnityEngine;

public static class ThrowableImpact
{
    public static bool DamageEnemies(Vector3 position, float radius, float damage)
    {
        HashSet<int> damagedEnemies = new HashSet<int>();
        bool hitEnemy = false;

        foreach (Collider hit in Physics.OverlapSphere(position, radius))
        {
            EnemyHealthScript health = hit.GetComponentInParent<EnemyHealthScript>();
            if (health == null || health.IsDead)
                continue;

            IEnemyHealth enemy = health.GetComponentInParent<IEnemyHealth>();
            MonoBehaviour owner = enemy as MonoBehaviour;
            int id = owner != null ? owner.GetInstanceID() : health.GetInstanceID();
            if (!damagedEnemies.Add(id))
                continue;

            health.TakeDamage(damage);
            hitEnemy = true;
        }

        if (hitEnemy)
            ScoreManager.Instance?.RegisterEffectiveConsumableUse();

        return hitEnemy;
    }
}
