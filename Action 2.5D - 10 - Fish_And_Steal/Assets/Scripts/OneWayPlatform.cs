using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class OneWayBoxCollider : MonoBehaviour
{

    public Player player;
    public BoxCollider bc;

    private void Start()
    {
        player = GameManager.Instance.player;
        bc = GetComponent<BoxCollider>();
    }

    void Update()
    {
        if (player.transform.position.y < transform.position.y + 1.1f)
        {
            bc.excludeLayers = LayerMask.GetMask("Player", "GrappleHook");
        }
        else
        {
            bc.excludeLayers = LayerMask.GetMask("GrappleHook");
        }
    }
}

