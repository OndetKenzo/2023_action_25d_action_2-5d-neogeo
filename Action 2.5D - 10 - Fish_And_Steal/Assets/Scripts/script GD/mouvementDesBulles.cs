using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouvementDesBulles : MonoBehaviour
{
    public Vector3 direction; // Direction par défaut, vous pouvez la modifier dans l'éditeur Unity
    private ParticleSystem ps;
    public Current script;

    private void Start()
    {
        direction = script.directionCurrent;
    }

    private void Update()
    {
        ps = GetComponent<ParticleSystem>();

        // Assurez-vous que le module de vélocité sur la durée de vie est activé
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;

        // Définir la direction de la vélocité sur la durée de vie des particules
        velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(direction.x/2);
        velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(direction.y/2);
        velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(direction.z/2);
    }
}
