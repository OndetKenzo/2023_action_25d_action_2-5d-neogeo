using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Player player;
    private void Start()
    {
        player = GameManager.Instance.player;
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            player.isDead = true;
        }
        Destroy(gameObject);
    }
}
