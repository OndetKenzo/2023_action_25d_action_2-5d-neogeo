using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretPassage : MonoBehaviour
{
    public float fadeDuration = 1.0f;

    private bool fadingOut = false;
    private Material material;
    private Color originalColor;
    private float fadeTimer = 0.0f;

    private void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        material = renderer.material;
        originalColor = material.color;
    }

    private void Update()
    {
        if (fadingOut)
        {
            float alpha = Mathf.Lerp(1.0f, 0.0f, fadeTimer / fadeDuration);
            Color newColor = originalColor;
            newColor.a = alpha;
            material.color = newColor;
            fadeTimer += Time.deltaTime;
            if (fadeTimer >= fadeDuration)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            fadingOut = true;
        }
    }
}