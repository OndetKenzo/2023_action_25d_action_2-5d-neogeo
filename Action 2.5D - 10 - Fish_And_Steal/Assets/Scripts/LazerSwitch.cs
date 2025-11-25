using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LazerSwitch : MonoBehaviour
{
    public Laser laser;
    public GameObject onModel;
    public GameObject offModel;
    public GameObject onLight;
    public GameObject offLight;
    float cooldown;

    public AudioSource impact;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (cooldown <= 0)
        {
            if (other.gameObject == GameManager.Instance.fish.gameObject)
            {
                Fish leFish = other.GetComponent<Fish>();
                if (leFish.fishStates.HasFlag(Fish.States.BoostingX) || leFish.fishStates.HasFlag(Fish.States.BoostingY))
                {
                    cooldown = 1.5f;
                    if (onModel.activeSelf)
                    {
                        PlaySFX(impact);
                        laser.isActive = !laser.isActive;
                        onModel.SetActive(false);
                        offModel.SetActive(true);
                        onLight.SetActive(false);
                        offLight.SetActive(true);
                    }
                }
            }
            if(other.tag == "Grappin")
            {
                cooldown = 1.5f;
                if (onModel.activeSelf)
                {
                    PlaySFX(impact);
                    laser.isActive = !laser.isActive;
                    onModel.SetActive(false);
                    offModel.SetActive(true);
                    onLight.SetActive(false);
                    offLight.SetActive(true);
                }
            }
        }
    }
}
