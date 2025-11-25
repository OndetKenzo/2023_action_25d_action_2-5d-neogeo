using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animation : MonoBehaviour
{
    public bool doAnimation, run, jump;
    public Vector3 oldPose;
    public Animator animator;
    public Player player;

    void Start()
    {
        oldPose = transform.position;
        player = GameManager.Instance.player;
    }
    void Update()
    {
        
        if(Input.GetKeyDown("p"))
        {
            doAnimation = true;
        }
        
        if(oldPose != transform.position)
        {
            oldPose = transform.position;
            run = true;
            doAnimation = false;
        }
        else
        {
            run = false;
        }

        if(GetComponent<Player>().findSomething)
        {
            animator.Play("grappin");
        }
        else if(player.playerStates.HasFlag(Player.States.AirBorne))
        {
            animator.Play("jump");
        }
        else if(doAnimation)
        {
            animator.Play("dance");
        }
        else if(run)
        {
            animator.Play("run");
        }
        else if(!run)
        {
            animator.Play("idle");
        }
    }
}
