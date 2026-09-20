namespace Nikil.Chakradhari
{
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TurretScript : MonoBehaviour, IEnemyHealth
{
    public Transform lookController;
    public GameObject bulletPair;
    public Transform bulletSpawn;
    Quaternion targetRotation;
    Quaternion prevRotation;
    float timer = 0;
    public float rotate90Time = 0.5f;
    public float minRotate90Time = 0.5f;
    float nextTime = 0f;
    bool canShoot = true;
    Animator anim;
    void Start()
    {
        nextTime = rotate90Time;
        prevRotation = lookController.transform.rotation;
        //InvokeRepeating(nameof(Shoot), 2, 2);
        anim =GetComponent<Animator>();
        anim.enabled = false;
    }
    void Update()
    {
        Vector3 playerPos = PlayerScript.GetPosition() + Vector3.up * 2;
        //float player = Vector3.Distance(playerPos, transform.position);
        timer += Time.deltaTime;
        if (timer > nextTime)
        {
            timer = 0f;
            prevRotation = lookController.transform.rotation;
            targetRotation = Quaternion.LookRotation(playerPos - lookController.transform.position);
            nextTime = Mathf.Max(rotate90Time * Quaternion.Angle(prevRotation, targetRotation) / 180f, minRotate90Time);
            //Debug.Log(Quaternion.Angle(prevRotation, targetRotation));
            if (canShoot)
            {
                Shoot();
            }
        }
        lookController.transform.rotation = Quaternion.Lerp(prevRotation, targetRotation, timer / nextTime);
    }
    void Shoot()
    {
        Instantiate(bulletPair, bulletSpawn.position, lookController.transform.rotation);
    }
    public void Die()
    {
        canShoot = false;
        anim.enabled = true;
        Invoke(nameof(Clean), 3f);
    }
    public void Clean()
    {
        Destroy(gameObject);
    }
}
}
