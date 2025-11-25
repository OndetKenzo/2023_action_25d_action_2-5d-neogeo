using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public LineRenderer lazer;
    public Transform bottom;
    public Transform top;
    public bool isActive;
    public bool once;
    public Vector3 direction;

    public AudioSource offSurface;
    public AudioSource offUnderwater;
    public AudioSource death;

    private void Awake()
    {
        once = false;
        lazer = GetComponent<LineRenderer>();
        isActive = true;
        direction = Vector3.Normalize(top.position - transform.position);
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {

            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(direction), out hit, Vector3.Distance(bottom.position, top.position), LayerMask.GetMask("Player", "Fish")))
            {
                Debug.DrawRay(transform.position, transform.TransformDirection(direction) * hit.distance, Color.yellow);

                if (hit.collider.tag == "Player")
                {
                    if (death != null)
                    {
                        PlaySFX(death);
                    }
                    GameManager.Instance.player.isDead = true;
                }
                if (hit.collider.tag == "Fish")
                {
                    if (death != null)
                    {
                        PlaySFX(death);
                    }
                    GameManager.Instance.fish.isDead = true;
                }
            }
            else
            {
                Debug.DrawRay(transform.position, transform.TransformDirection(direction) * 1000, Color.red);
            }
            lazer.SetPosition(0, bottom.position);
            lazer.SetPosition(1, top.position);
        }
        else
        {
            if (transform.position.z <= 0.5)
            {
                if (!once)
                {
                    if (offSurface != null)
                    {
                        PlaySFX(offSurface);
                    }
                    once = true;
                }
            }
            else
            {
                if (!once)
                {
                    if (offUnderwater != null)
                    {
                        PlaySFX(offUnderwater);
                    }
                    once = true;
                }
            }
            lazer.enabled = false;
        }
    }
}
