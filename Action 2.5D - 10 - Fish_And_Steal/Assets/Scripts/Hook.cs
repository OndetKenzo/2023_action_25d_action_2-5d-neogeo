using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hook : MonoBehaviour
{
    public bool collideSomething = false;
    public bool staticGuardTouched = false;
    public bool patrolGuardTouched = false;
    public int lenght = 50;
    public float speed;
    private float speedCount;
    public Player player;
    public StaticGuard enemyS;
    public PatrolGuard enemyP;
    public ParticleSystem system;
    public GameManager gameManager;
    public AudioSource impact;
    public AudioSource impactEnemy;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        player = GameManager.Instance.player;
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    private void Update()
    {
        if (!collideSomething)
        {
            float movement = speed * Time.deltaTime;
            transform.Translate(movement, 0f, 0f);

            if (lenght > speedCount)
            {
                speedCount += movement;
            }
            else
            {
                player.launch = false;
                player.hook = null;
                Destroy(gameObject);
                player.findSomething = false;
            }
        }
        else
        {
            if (Vector3.Distance(player.transform.position, transform.position) < 0.8f)
            {
                player.findSomething = false;
                player.reach = true;
                player.launch = false;
                player.hook = null;
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player" && other.tag != "KillingZone" && other.tag != "Spawner" && other.tag != "Collectibles" && other.tag != "EndLevelZone")
        {
            collideSomething = true;
            player.findSomething = true;
            system.Play();
            if (other.tag == "EnemyS")
            {
                PlaySFX(impactEnemy);
                enemyS = other.GetComponent<StaticGuard>();
                enemyS.isGrappled = true;
                staticGuardTouched = true;
            }
            if (other.tag == "EnemyP")
            {
                PlaySFX(impactEnemy);
                enemyP = other.GetComponent<PatrolGuard>();
                enemyP.isGrappled = true;
                patrolGuardTouched = true;
            }
        }
        else
        {
            PlaySFX(impact);
        }
    }

    
}
