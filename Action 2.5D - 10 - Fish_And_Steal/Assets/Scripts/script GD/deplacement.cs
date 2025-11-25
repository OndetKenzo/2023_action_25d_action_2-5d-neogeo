using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deplacement : MonoBehaviour
{
    public Vector3 mouvement;
    public float tempsEntreLesMouvement;
    private bool highter;

    void Start()
    {
        StartCoroutine("hautBas");
    }

    void FixedUpdate()
    {
        if(highter)
        {
            transform.Translate((mouvement.x * -1) * Time.deltaTime, (mouvement.y * -1) * Time.deltaTime, (mouvement.z * -1) * Time.deltaTime);
        }
        else 
        {
            transform.Translate(mouvement * Time.deltaTime);
        }
    }

    IEnumerator hautBas()
    {
        yield return new WaitForSeconds(tempsEntreLesMouvement);
        highter = !highter;
        StartCoroutine("hautBas");
        yield return null;
    }
}
