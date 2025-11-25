using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishSwitchPoint : MonoBehaviour
{
    public GameObject fishSpawnPoint;
    public Player player;

    // Start is called before the first frame update
    void Start()
    {
        player = GameManager.Instance.player;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            player.fishSwitchPoint = this;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            player.fishSwitchPoint = null;
        }
    }
}
