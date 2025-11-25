using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkPointEffect : MonoBehaviour
{
    public Material green;
    public MeshRenderer light;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            light.material = green;
        }
    }
}
