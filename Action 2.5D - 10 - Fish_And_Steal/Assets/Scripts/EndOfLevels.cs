using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndOfLevels : MonoBehaviour
{
    public Fade blackScreen;
    // Start is called before the first frame update
    void Start()
    {
        blackScreen.GetComponent<Fade>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == GameManager.Instance.player.tag)
        {
            blackScreen.isFadeOut = true;
            GameManager.Instance.levelEnded = true;
            if (blackScreen.GetComponent<CanvasGroup>().alpha >= 1)
            {
                GameManager.Instance.levelEnded = false; ;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
}
