using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Current : MonoBehaviour
{
    public Vector3 directionCurrent;
    public float currentStrength;
    public AudioSource stream;
    public AudioClip[] streamClip;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    public void StreamSound()
    {
        stream.clip = streamClip[Random.Range(0, 2)];
        PlaySFX(stream);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == GameManager.Instance.fish.gameObject)
        {
            PlaySFX(stream);
            Fish leFish = other.GetComponent<Fish>();
            leFish.currentPush += directionCurrent.normalized * currentStrength;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == GameManager.Instance.fish.gameObject)
        {
            Fish leFish = other.GetComponent<Fish>();
            leFish.currentPush -= directionCurrent.normalized * currentStrength;
        }
    }
}
