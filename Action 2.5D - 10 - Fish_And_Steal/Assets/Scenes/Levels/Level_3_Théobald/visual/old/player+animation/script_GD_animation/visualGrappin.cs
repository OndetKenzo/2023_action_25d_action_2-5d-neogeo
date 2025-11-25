using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class visualGrappin : MonoBehaviour
{
    public GameObject player;
    public GameObject reticule;
    public GameObject Grappin;
    
    void Update()
    {

        
        if(reticule.transform.rotation.z > 0.7 || reticule.transform.rotation.z < -0.7)
        {
           
            transform.localRotation = Quaternion.Euler(0, -90, 180);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, -90, 0);
        }
        
        if(player.GetComponent<Player>().getGrappinInput)
        {
            Grappin.SetActive(false);
        }
        else 
        {
            Grappin.SetActive(true);
        }
    }
}
