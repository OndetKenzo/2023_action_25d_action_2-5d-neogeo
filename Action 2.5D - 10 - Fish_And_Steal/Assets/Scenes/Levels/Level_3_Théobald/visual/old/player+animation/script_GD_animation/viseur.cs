using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class viseur : MonoBehaviour
{
    public Transform direction; 
    public float raycastDistance = 100f; 
    public LayerMask obstacles; 
    public Vector3 positionDeLaCible;
    public GameObject Cible;

    void Update()
    {
        Vector3 directionRaycast = direction.position - transform.position;
        Ray ray = new Ray(transform.position, directionRaycast.normalized);
        RaycastHit hit;

        // Lance le raycast et stocke le point de contact s'il y a une collision
        if (Physics.Raycast(ray, out hit, raycastDistance, obstacles))
        {
            positionDeLaCible = hit.point; 
        }
        else
        {
            // Si le raycast ne touche rien, utilisez simplement la direction
            positionDeLaCible = transform.position + directionRaycast.normalized * raycastDistance;
        }
    }

    void FixedUpdate()
    {
        // Met à jour la position de l'objet Cible
        Cible.transform.position = positionDeLaCible;
    }
}
