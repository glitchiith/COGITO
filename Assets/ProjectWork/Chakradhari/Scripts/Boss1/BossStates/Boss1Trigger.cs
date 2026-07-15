using UnityEngine;

interface IBoss1Trigger
{
    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs);
}