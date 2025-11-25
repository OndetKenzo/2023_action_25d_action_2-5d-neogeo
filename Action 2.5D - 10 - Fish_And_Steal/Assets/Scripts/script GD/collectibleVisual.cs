using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collectibleVisual : MonoBehaviour
{
    public bool bigger = false;
    public float speed = 0.05f, rotationSpeed = 20;

    void FixedUpdate()
    {
        if (bigger)
        {
            transform.localScale = new Vector3(transform.localScale.x - speed, transform.localScale.y - speed, transform.localScale.z - speed);
            if (transform.localScale.x <= 0.6f)
            {
                bigger = !bigger;
            }
        }
        else
        {
            transform.localScale = new Vector3(transform.localScale.x + speed, transform.localScale.y + speed, transform.localScale.z + speed);
            if (transform.localScale.x >= 1)
            {
                bigger = !bigger;
            }
        }

        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}
