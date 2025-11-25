using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointLocation : MonoBehaviour
{
    public void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, new Vector3(0.3f, 0.3f, 0.3f));
    }
}
