using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DisplayCollectibles : MonoBehaviour
{
    private TextMeshProUGUI finalScore;
    // Start is called before the first frame update
    void Start()
    {
        finalScore = GameObject.FindGameObjectWithTag("Score").GetComponent<TextMeshProUGUI>() as TextMeshProUGUI;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == GameManager.Instance.player.tag)
        {
            finalScore.enabled = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == GameManager.Instance.player.tag)
        {
            finalScore.enabled = false;
        }
    }
}
