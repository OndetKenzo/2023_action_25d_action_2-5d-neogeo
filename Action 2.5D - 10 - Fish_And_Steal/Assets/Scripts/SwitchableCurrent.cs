using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchableCurrent : MonoBehaviour
{
    public List<Vector3> currents;
    public List<float> currentsStrengths;
    public int selectedCurrent;
    public bool fishInCurrent;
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
            fishInCurrent = true;
            Fish leFish = other.GetComponent<Fish>();
            AddCurrent(leFish);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == GameManager.Instance.fish.gameObject)
        {
            fishInCurrent = false;
            Fish leFish = other.GetComponent<Fish>();
            RemoveCurrent(leFish);
        }
    }

    public void AddCurrent(Fish leFish)
    {
        leFish.currentPush += currents[selectedCurrent].normalized * currentsStrengths[selectedCurrent];
    }

    public void RemoveCurrent(Fish leFish)
    {
        leFish.currentPush = Vector3.zero;
    }
}
