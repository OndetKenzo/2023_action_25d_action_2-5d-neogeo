using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class porte : MonoBehaviour
{
    private bool fermer;
    public GameObject Porte;
    public Animator anim;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if(!fermer)
            {
                anim.Play("porte");
                fermer = true;
            }
        }
    }
}
