using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fade : MonoBehaviour
{
    private float transparence;
    public bool isFadeOut;
    public float step = 0.01f;
    // Start is called before the first frame update
    void Start()
    {
        transparence = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        transparence = Mathf.Clamp(transparence, 0, 1);
        if(isFadeOut)
        {
            transparence += step;
        }
        else
        {
            transparence -= step;
        }
        GetComponent<CanvasGroup>().alpha = transparence;
    }
}
