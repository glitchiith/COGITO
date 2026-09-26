using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TurretScript : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 10;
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
    public float deathTime = 2f;
    public int continuousNum = 5;
    int bulletCounter = 0;
    public float reloadTime = 3f;
    Animator anim;
    Quaternion deathRotation;
    void Start()
    {
        nextTime = rotate90Time;
        prevRotation = lookController.transform.rotation;
        anim = GetComponent<Animator>();
        anim.enabled = false;
    }
    void Update()
    {
        Vector3 playerPos = PlayerScript.GetPosition() + Vector3.up * 2;
        //float player = Vector3.Distance(playerPos, transform.position);
        timer += Time.deltaTime;
        if (timer > nextTime)
        {
            //Debug.Log(Quaternion.Angle(prevRotation, targetRotation));
            if (canShoot)
            {
                timer = 0f;
                prevRotation = lookController.transform.rotation;
                targetRotation = Quaternion.LookRotation(playerPos - lookController.transform.position);
                nextTime = Mathf.Max(rotate90Time * Quaternion.Angle(prevRotation, targetRotation) / 180f, minRotate90Time);
                Shoot();
            }
        }
        lookController.transform.rotation = Quaternion.Lerp(prevRotation, targetRotation, timer / nextTime);
    }
    void Shoot()
    {
        AudioManager.instance.PlaySFXAtPosition(
            "Turret Blast",
            bulletSpawn.position
        );
        if (bulletCounter >= continuousNum)
        {
            bulletCounter = 0;
            nextTime = reloadTime;
            return;
        }
        bulletCounter += 1;
        GameObject shot = Instantiate(bulletPair, bulletSpawn.position, lookController.transform.rotation);
        foreach (BulletScript bullet in shot.GetComponentsInChildren<BulletScript>())
            bullet.SetDamage(12f);
    }
    public void Die()
    {
        canShoot = false;
        nextTime = 1f;
        deathRotation = lookController.transform.rotation * Quaternion.Euler(45f, 0, 0);
        targetRotation = deathRotation;
        Invoke(nameof(Clean), 3f);
        //anim.enabled = true;
        //StartCoroutine(DieAnim());
    }
    // IEnumerator DieAnim()
    // {
    //     float timer = 0f;
    //     prevRotation = lookController.transform.rotation;
    //     while (timer < deathTime)
    //     {
    //         timer += Time.deltaTime;
    //         lookController.transform.rotation = Quaternion.Lerp(prevRotation, deathRotation, timer / nextTime);
    //         yield return null;
    //     }
    //     yield break;
    // }
    public void Clean()
    {
        Destroy(gameObject);
    }
}
