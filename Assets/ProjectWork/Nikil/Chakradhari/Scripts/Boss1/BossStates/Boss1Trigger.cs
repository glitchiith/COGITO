namespace Nikil.Chakradhari
{
using UnityEngine;

interface IBoss1Trigger
{
    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs);
    //public void OnBossTriggerEnter(Collider other, Boss1Script bs);
}
}
