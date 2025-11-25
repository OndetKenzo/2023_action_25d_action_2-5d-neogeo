using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirborne : MonoBehaviour
{
    public ParticleSystem Dust;
    private void Start()
    {
        Dust = GameObject.Find("Dust").GetComponent<ParticleSystem>();
    }
    public void UpdateAirborne(Player player)
    {
        AddMovementWalking(player);
        ApplyGravity(player);
        Accelerate(player);
        Move(player);
        if (player.playerStates.HasFlag(Player.States.AirBorne))
        {
            StartCoroutine("DustTime");
        }
    }

    IEnumerator DustTime()
    {
        if (Dust != null)
        {
            yield return new WaitForSeconds(0.07f);
            Dust.Stop();
        }
    }



    void Move(Player player)
    {
        player.movement.y = player.velocity * Time.deltaTime;
        player.movement.x *= player.speed * Time.deltaTime;
        player.characterController.Move(player.movement);
    }

    void Accelerate(Player player)
    {
        if (player.playerStates.HasFlag(Player.States.Walking))
        {
            if (player.horizontalJoystickPush * player.movement.x < 0)
            {
                player.speed -= player.deceleration * 2 * Time.deltaTime;
                player.momentumSpeed -= player.deceleration * 2 * Time.deltaTime;
                if (player.speed > player.runningSpeed)
                {
                    player.speed = player.runningSpeed;
                }
            }
            else
            {
                if (player.horizontalJoystickPush != 0)
                {
                    player.speed += player.acceleration * 2 * Time.deltaTime;
                    if (player.momentumSpeed < player.runningSpeed)
                    {
                        player.momentumSpeed += player.acceleration * 2 * Time.deltaTime;
                        player.momentumDir = player.movement.x;
                    }
                }
                if (player.runningSpeed < player.momentumSpeed)
                {
                    if (player.speed > player.momentumSpeed)
                    {
                        player.speed = player.momentumSpeed;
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
            if (player.speed < 0)
            {
                player.speed = 0;
            }
        }
        else
        {
            if (player.speed > 0)
            {
                player.speed -= player.deceleration / 2 * Time.deltaTime;
            }
            else
            {
                player.speed = 0;
            }
            if (player.momentumSpeed > 0)
            {
                player.momentumSpeed -= player.deceleration / 2 * Time.deltaTime;
            }
            else
            {
                player.momentumSpeed = 0;
            }
        }
    }

    void AddMovementWalking(Player player)
    {
        if (player.speed <= player.momentumSpeed)
        {
            player.movement.x = player.momentumDir;
        }
        else
        {
            player.movement.x = player.horizontalJoystickPush;
        }
    }

    void ApplyGravity(Player player)
    {
        player.velocity -= GameManager.Instance.gravity * GameManager.Instance.gravityScale;
    }
}
