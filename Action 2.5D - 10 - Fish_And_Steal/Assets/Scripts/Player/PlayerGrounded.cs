using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGrounded : MonoBehaviour

{
    public void UpdateGrounded(Player player)
    {
        player.velocity = -1f;
        player.movement.y = 0f;
        AddMovementWalking(player);
        Accelerate(player);
        Move(player);
        Jump(player);
    }
    private void Start()
    {
        Dust = GameObject.Find("Dust").GetComponent<ParticleSystem>();
    }
    void Accelerate(Player player)
    {
        if (player.playerStates.HasFlag(Player.States.Walking))
        {
            player.speed += player.acceleration * Time.deltaTime;
        }
        else
        {
            player.speed -= player.deceleration * Time.deltaTime;
        }
        

        if (player.speed < 0f)
        {
            player.speed = 0f;
        }
        if (Mathf.Abs(player.horizontalJoystickPush) < 0.5f)
        {
            if (player.speed > player.walkingSpeed)
            {
                player.speed = player.walkingSpeed;
            }
        }
        else
        {
            if (player.speed > player.runningSpeed)
            {
                player.speed = player.runningSpeed;
            }
        }
    }

    void AddMovementWalking(Player player)
    {
        if (player.playerStates.HasFlag(Player.States.Walking))
        {
            if (!InputsManager.Instance.controller)
            {
                if (player.playerStates.HasFlag(Player.States.FacingRight))
                {
                    player.horizontalJoystickPush = 1;
                }
                else
                {
                    player.horizontalJoystickPush = -1;
                }
            }
        }
        player.movement.x = player.horizontalJoystickPush;
    }

    void Move(Player player)
    {
        player.momentumSpeed = player.speed;
        player.momentumVelocity = player.velocity;
        player.momentumDir = player.movement.x;
        player.movement.y = player.velocity;
        player.movement.x *= player.speed * Time.deltaTime;
        player.characterController.Move(player.movement);
    }
    
    public ParticleSystem Dust;
    void Jump(Player player)
    {
        if (player.playerStates.HasFlag(Player.States.CanJump))
        {
            player.velocity += Mathf.Sqrt(player.jumpForce * 3f * GameManager.Instance.gravity);
            print(player.velocity);
            print(player.movement);
            player.playerStates |= Player.States.AirBorne;
            player.playerStates &= ~Player.States.CanJump;
            ActivateParticleSystem(true);
        }
    }
    void ActivateParticleSystem(bool activate)
    {
        if (Dust != null)
        {
            if (activate)
            {
                Dust.Play();
            }
            else
            {
                Dust.Stop();
            }
        }
    }
}
