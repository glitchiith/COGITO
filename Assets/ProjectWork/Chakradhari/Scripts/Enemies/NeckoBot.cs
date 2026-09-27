using System.Collections;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(LineRenderer))]
public class NeckoBot : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 10;
    public int attackPenalty = 1;
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int ChaseHash = Animator.StringToHash("Chase");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    NavMeshAgent agent;
    Animator anim;
    bool shouldChase = true;
    public float maxPlayerDistance = 10f;
    float timer = 0f;
    public float dirUpdateTime = 2f;
    public float laserDamageSpeed = 1f;
    public float laserTime = 5f;
    public float laserGrowDelay = 0.5f;
    public float laserStartDelay = 0.7f;
    public float maxRotateVelocity = 50f;
    public Transform laserStart;
    public LayerMask noLaser;
    public float cleanTime = 3f;
    Coroutine laserCoroutine;
    AudioSource laserAudio;
    public LaserParticleScript laserParticleScript;
    LineRenderer lr;
    void Awake()
    {
        maxPlayerDistance *= maxPlayerDistance;
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        lr = GetComponent<LineRenderer>();
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (shouldChase)
        {
            if (timer > dirUpdateTime)
            {
                timer = 0f;
                agent.SetDestination(PlayerScript.GetPosition());
                anim.SetBool(ChaseHash, true);
            }
            if (Vector3.Distance(PlayerScript.GetPosition(), transform.position) < agent.stoppingDistance)
            {
                shouldChase = false;
                agent.isStopped = true;
                agent.ResetPath();
                laserCoroutine = StartCoroutine(Laser());
            }
        }
    }
    IEnumerator Laser()
    {
        lr.SetPosition(0, Vector3.zero);
        lr.SetPosition(1, Vector3.zero);
        lr.enabled = true;
        agent.updateRotation = false;
        shouldChase = false;
        anim.SetBool(AttackHash, true);
        float laserTimer = 0f;
        while (laserTimer < laserStartDelay)
        {
            laserTimer += Time.deltaTime;
            yield return null;
        }
        laserTimer = 0f;
        laserParticleScript.StartAfterDelay(laserGrowDelay);
        laserAudio = AudioManager.instance?.PlaySFXLoop("Lasers", laserStart);
        while (laserTimer < laserGrowDelay)
        {
            laserTimer += Time.deltaTime;
            ShootLaser(laserTimer / laserGrowDelay);
            yield return null;
        }
        laserTimer = 0f;
        while (laserTimer < laserTime)
        {
            laserTimer += Time.deltaTime;
            Vector3 toPlayer = PlayerScript.GetPosition() - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude < maxPlayerDistance && toPlayer.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    Quaternion.LookRotation(toPlayer, Vector3.up),
                    Time.deltaTime * maxRotateVelocity);
            }
            else
            {
                break;
            }
            ShootLaser();
            yield return null;
        }
        shouldChase = true;
        agent.isStopped = false;
        agent.updateRotation = true;
        anim.SetBool(AttackHash, false);
        laserParticleScript.StopParticles();
        AudioManager.instance?.StopSFXLoop(laserAudio);
        laserAudio = null;
        lr.enabled = false;
        yield break;
    }
    void ShootLaser(float? fraction = null)
    {
        if (Physics.Raycast(
                origin: laserStart.position,
                direction: transform.forward,
                hitInfo: out RaycastHit ray,
                maxDistance: 1000f,
                ~noLaser
               )
            )
        {
            //Debug.Log("Attacked" + ray.collider.name);
            lr.enabled = true;
            lr.SetPosition(0, laserStart.position);
            if (fraction == null)
            {
                lr.SetPosition(1, ray.point);
                laserParticleScript.SetPosition(ray.point);
            }
            else
            {
                lr.SetPosition(1, laserStart.position + (ray.point - laserStart.position) * fraction.Value);
                Debug.Log(fraction.Value);
            }

            if (ray.collider.TryGetComponent(out HealthScript hs))
            {
                hs.TakeDamage(laserDamageSpeed * Time.deltaTime, false,
                    attackPenalty, this, true);
            }
            if (ray.collider.TryGetComponent(out EnemyHealthScript ehs))
            {
                ehs.TakeDamage(laserDamageSpeed * Time.deltaTime, false);
            }
            //Invoke(nameof(StopLaser), laserLifetime);
        }
    }

    public void Die()
    {
        if (laserCoroutine != null)
        {
            StopCoroutine(laserCoroutine);
            Debug.Log("Stopped Laser Coroutine");
        }
        AudioManager.instance?.StopSFXLoop(laserAudio);
        laserAudio = null;
        shouldChase = false;
        agent.updateRotation = false;
        agent.updatePosition = false;
        lr.enabled = false;
        anim.SetBool(AttackHash, false);
        anim.SetBool(ChaseHash, false);
        anim.SetTrigger(DieHash);
        Invoke(nameof(Delete), cleanTime);
    }
    void Delete()
    {
        Destroy(gameObject);
    }
}
