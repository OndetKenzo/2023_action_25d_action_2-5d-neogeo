using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class faireFaceALaCam : MonoBehaviour
{
    public GameObject cam;
    void Start()
    {
        cam = GameObject.FindWithTag("MainCamera");
    }

    void Update()
    {
        transform.LookAt(cam.transform);
    }
}
