using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class respawn : MonoBehaviour
{
    public GameObject gameManager,particleObject;
    public AudioSource checkPoint;
    private bool once;
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            gameManager.GetComponentInParent<GameManager>().spawnPositionPlayer = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
            if(!once)
            {
                PlaySFX(checkPoint);
                once = true;
                Instantiate(particleObject, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z), Quaternion.identity);
            }
        }
    }
}
