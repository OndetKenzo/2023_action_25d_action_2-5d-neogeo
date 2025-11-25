using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolGuard : MonoBehaviour
{
    public GameObject Blood, RagDoll;
    private Vector3 BloodPosition;
    public GameObject BloodPrefab;
    public Transform pointA;
    public Transform pointB;
    public Transform vision;
    public GameObject bulletEnemy;
    public Transform bulletSpawn;
    public float speedBullet = 0;
    public float duration = 3f;
    public float stunDelay = 5f;
    public float freezeDelay = 2f;
    public float stunDelayCount;
    public float tempoBtwBulletCount;
    public float tempoBtwBullet = 1f;
    public float delayBeforeShootCount;
    public float delayBeforeShoot = 1f;
    public float visionRange;
    public float visionAngle;
    public float visionRangeAlerted;
    public float visionAngleAlerted;
    public bool isInvincible;
    public bool moveBack;
    public bool isGrappled;
    public NavMeshAgent enemy;
    public VisionCone alertState;
    public Material guardColor;
    public Player player;
    public Vector3 basePosition;
    private Quaternion RotationBlood;

    private bool once;
    private bool once_2;
    private bool onceFound;
    private bool onceFalseAlarm;
    private Transform target;

    public AudioSource voiceLine;
    public AudioSource shoot;
    public AudioClip[] voiceLineClip;
    public AudioClip[] shootClip;

    // Start is called before the first frame update
    void Start()
    {
        Blood = GameObject.Find("PosSang");
        if (isInvincible)
        {
            guardColor.color = Color.gray;
        }
        once = false;
        player = GameManager.Instance.player;
        isGrappled = false;
        alertState = GetComponentInChildren<VisionCone>();
        guardColor = GetComponent<Renderer>().material;
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        basePosition = transform.position;
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    public void ShootSound()
    {
        shoot.clip = shootClip[Random.Range(0, 4)];
        PlaySFX(shoot);
    }
    public void FoundSound()
    {
        voiceLine.clip = voiceLineClip[Random.Range(4, 6)];
        PlaySFX(voiceLine);
    }
    public void FalseAlarmSound()
    {
        voiceLine.clip = voiceLineClip[Random.Range(0, 3)];
        PlaySFX(voiceLine);
    }

    // Update is called once per frame
    void Update()
    {
        RotationBlood = player.transform.rotation;
        if (alertState.isAlerted)
        {
            isGrappled = false;
            if (!onceFound)
            {
                FoundSound();
                onceFound = true;
            }
            StopCoroutine("Patrol");
            alertState.VisionRange = visionRangeAlerted;
            alertState.VisionAngle = visionAngleAlerted;
            guardColor.color = Color.yellow;
            enemy.destination = target.position;
            if (delayBeforeShootCount >= delayBeforeShoot)
            {
                if (tempoBtwBulletCount >= tempoBtwBullet)
                {
                    Shoot();
                    ShootSound();
                    tempoBtwBulletCount = 0f;
                }
                tempoBtwBulletCount += Time.deltaTime;
            }
            delayBeforeShootCount += Time.deltaTime;
            onceFalseAlarm = false;
        }
        else
        {
            if (isInvincible)
            {
                guardColor.color = Color.gray;
            }
            else
            {
                guardColor.color = Color.red;
            }
            if (!onceFalseAlarm)
            {
                FalseAlarmSound();
                onceFalseAlarm = true;
            }
            onceFound = false;
            StartCoroutine("Patrol");
            delayBeforeShootCount = 0f;
            tempoBtwBulletCount = 0f;
            alertState.VisionRange = visionRange;
            alertState.VisionAngle = visionAngle;
        }
        if (isGrappled && !alertState.isAlerted && !isInvincible)
        {
            if (Vector3.Distance(player.transform.position, transform.position) < 2f)
            {
                if (!once)
                {
                    StartCoroutine("FreezeFrame");
                }
                if (once) 
                {
                    once_2 = false;
                    once = false;
                    transform.position = basePosition;
                    isGrappled = false;
                    this.gameObject.SetActive(false);
                }
            }
        }
    }
    void Shoot()
    {
        bulletSpawn.transform.LookAt(target);
        GameObject bullet = Instantiate(bulletEnemy);
        Physics.IgnoreCollision(bullet.GetComponent<Collider>(), bulletSpawn.parent.GetComponent<Collider>());
        bullet.transform.position = bulletSpawn.position;
        Vector3 rotation = bulletSpawn.transform.rotation.eulerAngles;
        bullet.transform.rotation = Quaternion.Euler(rotation.x, transform.eulerAngles.y, rotation.z);
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward * speedBullet, ForceMode.Impulse);
        StartCoroutine(DestroyBullet(bullet, duration));
    }
    private IEnumerator DestroyBullet(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(bullet);
    }
    public IEnumerator FreezeFrame()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(freezeDelay);
        if(!once_2)
        {
            BloodPosition = transform.position;
            Instantiate(BloodPrefab, BloodPosition, RotationBlood);
            Instantiate(RagDoll, transform.position, transform.rotation);
            once_2 = true;
        }
        Time.timeScale = 1f;
        once = true;
        yield return null;
    }

    private IEnumerator Patrol()
    {
        yield return null;
        if (moveBack == true)
        {
            enemy.SetDestination(pointA.position);
            if (!enemy.pathPending)
            {
                if (enemy.remainingDistance <= enemy.stoppingDistance)
                {
                    vision.Rotate(Vector3.forward, -180f);
                    transform.Rotate(Vector3.up, 180f);
                    moveBack = false;
                }
            }
        }
        else
        {
            enemy.SetDestination(pointB.position);
            if (!enemy.pathPending)
            {
                if (enemy.remainingDistance <= enemy.stoppingDistance)
                {
                    vision.Rotate(Vector3.forward, -180f);
                    transform.Rotate(Vector3.up, 180f);
                    moveBack = true;
                }
            }
        }
    }
}
