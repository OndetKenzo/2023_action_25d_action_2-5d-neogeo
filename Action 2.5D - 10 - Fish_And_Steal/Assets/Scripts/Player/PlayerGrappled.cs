using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGrappled : MonoBehaviour
{
    public ParticleSystem Dust;
    private void Start()
    {
        Dust = GameObject.Find("Dust").GetComponent<ParticleSystem>();
    }
    public void UpdateGrappled(Player player)
    {
        MoveTowardsTarget(player);
    }
    public void MoveTowardsTarget(Player player)
    {
        if (player.hook != null)

        {
            StartCoroutine("DustTime");
            player.playerStates &= ~Player.States.Grounded;
            player.playerStates &= ~Player.States.AirBorne;
            Vector3 direction = player.hook.transform.position - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, player.hook.transform.position, player.speedWhileGrappled * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(direction.normalized);
            player.velocity = 0f;
        }
    }
    IEnumerator DustTime()
    {
        if (Dust != null)
        {
            yield return new WaitForSeconds(0.05f);
            Dust.Stop();
        }
    }

}