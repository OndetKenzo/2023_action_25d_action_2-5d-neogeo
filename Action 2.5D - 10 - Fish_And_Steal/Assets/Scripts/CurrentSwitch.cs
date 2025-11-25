using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CurrentSwitch : MonoBehaviour
{
    public SwitchableCurrent current;
    public GameObject onModel;
    public GameObject offModel;
    Fish theFish;
    float cooldown;

    // Start is called before the first frame update
    void Start()
    {
        theFish = GameManager.Instance.fish;
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown > 0)
        {
            offModel.SetActive(true);
            onModel.SetActive(false);
            cooldown -= Time.deltaTime;
        }
        else
        {
            onModel.SetActive(true);
            offModel.SetActive(false);
        }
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
                    CheckIfFishInCurrent();
                    cooldown = 1.5f;
                    current.selectedCurrent = (current.selectedCurrent + 1) % current.currents.Count;
                    CheckIfFishInCurrent();
                }
            }
            if (other.tag == "Grappin")
            {
                cooldown = 1.5f;
                current.selectedCurrent = (current.selectedCurrent + 1) % current.currents.Count;
                CheckIfFishInCurrent();
            }
        }
    }

    private void CheckIfFishInCurrent()
    {
        if (current.fishInCurrent)
        {
            current.RemoveCurrent(theFish);
            current.AddCurrent(theFish);
        }
    }
}
