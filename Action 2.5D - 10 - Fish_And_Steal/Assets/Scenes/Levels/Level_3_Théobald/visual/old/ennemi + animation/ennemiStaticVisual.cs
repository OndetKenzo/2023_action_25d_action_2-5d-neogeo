using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ennemiStaticVisual : MonoBehaviour
{
    public Animator animator;
    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        // Comparer la position actuelle avec la position précédente
        if (transform.position != lastPosition)
        {
            // Si la position a changé, le GameObject est en mouvement, jouer l'animation de mouvement
            animator.Play("walk");
        }
        else
        {
            // Si la position n'a pas changé, le GameObject est immobile, jouer l'animation d'arrêt
            animator.Play("idle");
        }

        // Mettre à jour la dernière position
        lastPosition = transform.position;
    }
}
