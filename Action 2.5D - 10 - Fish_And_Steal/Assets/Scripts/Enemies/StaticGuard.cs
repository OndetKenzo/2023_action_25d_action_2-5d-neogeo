using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StaticGuard : MonoBehaviour
{
    public GameObject BloodPrefab;
    private Vector3 BloodPosition;
    public VisionCone alertState;
    public SkinnedMeshRenderer guardColor;
    public Material InvisibleColor, normalColor;
    public GameObject bulletEnemy;
    public Player player;
    public float speedBullet;
    public float duration = 3f;
    public float delay = 5f;
    public float stunDelay = 5f;
    public float stunDelayCount;
    public float freezeDelay;
    public float tempoBtwBulletCount;
    public float tempoBtwBullet = 1f;
    public float delayBeforeShootCount;
    public float delayBeforeShoot = 1f;
    public float visionRange;
    public float visionAngle;
    public float visionRangeAlerted;
    public float visionAngleAlerted;
    public bool canTurn;
    public bool isInvincible;
    public bool isGrappled;
    public NavMeshAgent enemy;
    public Transform bulletSpawn;
    public Transform vision;
    public Vector3 basePosition;
    public GameObject blood;
    public GameObject RagDoll;

    private bool once;
    private bool once_2;
    private bool onceFound;
    private bool onceFalseAlarm;
    private Transform target;
    private Quaternion RotationBlood;

    public AudioSource voiceLine;
    public AudioSource shoot;
    public AudioClip[] voiceLineClip;
    public AudioClip[] shootClip;

    // Start is called before the first frame update
    void Start()
    {
        onceFalseAlarm = true;
        onceFound = false;
        blood = GameObject.Find("PosSang");
        once = false;
        player = GameManager.Instance.player;
        isGrappled = false;
        alertState = GetComponentInChildren<VisionCone>();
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
            enemy.destination = target.position;
            if(delayBeforeShootCount >= delayBeforeShoot)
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
                Material[] materials = guardColor.materials;
                materials[4] = InvisibleColor;
            }
            else
            {
                guardColor.materials[4] = normalColor;
            }
            if (canTurn)
            {
                StartCoroutine("Patrol");
            }
            if (!onceFalseAlarm)
            {
                FalseAlarmSound();
                onceFalseAlarm = true;
            }
            onceFound = false;
            delayBeforeShootCount = 0f;
            tempoBtwBulletCount = 0f;
            alertState.VisionRange = visionRange;
            alertState.VisionAngle = visionAngle;
        }
        if(isGrappled && !alertState.isAlerted && !isInvincible)
        {            
            if (Vector3.Distance(player.transform.position, transform.position) < 2f)
            {               
                if (!once)
                {
                   StartCoroutine("FreezeFrame");
                }
                if(once)
                {
                    if (blood != null)
                    {
                        BloodPosition = blood.transform.position;
                        Instantiate(BloodPrefab, BloodPosition, RotationBlood);
                    }
                    this.gameObject.SetActive(false);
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
    public IEnumerator Patrol()
    {
        yield return new WaitForSeconds(delay);
        transform.Rotate(Vector3.up, 180f);
        vision.Rotate(Vector3.forward, -180f);
        StopCoroutine("Patrol");
        yield return null;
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
}
