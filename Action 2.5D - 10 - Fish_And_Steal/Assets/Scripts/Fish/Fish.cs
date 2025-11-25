using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Fish : MonoBehaviour
{
    [System.Flags] public enum States
    {
        Default = 0,
        Active = 1 << 0,
        FacingRight = 1 << 1,
        FacingLeft = 1 << 2,
        FacingUp = 1 << 3,
        FacingDown = 1 << 4,
        Swimming = 1 << 5,
        BoostingX = 1 << 6,
        BoostingY = 1 << 7,
        CanMove = 1 << 8,
        CanBoost = 1 << 9,
    }

    [SerializeField] public float fastSwimSpeed;
    [SerializeField] public float slowSwimSpeed;
    public Vector2 speed;
    [SerializeField] public float acceleration;
    [SerializeField] public float BoostForce;
    public Vector3 movement;
    public Vector2 JoystickPush;
    public CharacterController characterController;
    [SerializeField] public States fishStates;
    public bool isDead;

    public AudioSource dash;
    public AudioClip[] dashClip;

    public Vector3 currentPush;

    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead)
        {
            if (CheckActive())
            {
                CheckBoosting();
                Rotate();
                AddMovementSwimming();
                Accelerate();
                Boost();
                Move();
            }
            if (currentPush != Vector3.zero)
            {
                movement = currentPush * Time.deltaTime;
                characterController.Move(movement);
            }
        }
        else
        {
            movement = Vector3.zero;
            speed = Vector2.zero;
        }
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    public void DashSound()
    {
        dash.clip = dashClip[Random.Range(0, 2)];
        PlaySFX(dash);
    }
    void Rotate()
    {
        Vector3 rotate = Vector3.zero;
        if (fishStates.HasFlag(States.FacingLeft))
        {
            rotate.y = -90;
        }
        if (fishStates.HasFlag(States.FacingRight))
        {
            rotate.y = 90;
        }
        float rotateXFactor = Mathf.Abs(JoystickPush.x) + Mathf.Abs(JoystickPush.y);
        if (rotateXFactor != 0)
        {
            if (fishStates.HasFlag(States.FacingUp) && JoystickPush.y > 0.5)
            {
                rotate.x = -90 / (Mathf.Abs(JoystickPush.x) + Mathf.Abs(JoystickPush.y));
            }
            if (fishStates.HasFlag(States.FacingDown) && JoystickPush.y < -0.5)
            {
                rotate.x = 90 / (Mathf.Abs(JoystickPush.x) + Mathf.Abs(JoystickPush.y));
            }
        }
        else
        {
            rotate.x = 0;
        }

        transform.rotation = Quaternion.Euler(rotate);
    }

    public void InputMove(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            if (context.ReadValue<Vector2>() != Vector2.zero)
            {
                fishStates |= States.Swimming;
                if (context.ReadValue<Vector2>().x < 0f)
                {
                    fishStates |= States.FacingLeft;
                }
                else
                {
                    fishStates &= ~States.FacingLeft;
                }
                if (context.ReadValue<Vector2>().x > 0f)
                {
                    fishStates |= States.FacingRight;
                }
                else
                {
                    fishStates &= ~States.FacingRight;
                }
                if (context.ReadValue<Vector2>().y < 0f)
                {
                    fishStates |= States.FacingDown;
                }
                else
                {
                    fishStates &= ~States.FacingDown;
                }
                if (context.ReadValue<Vector2>().y > 0f)
                {
                    fishStates |= States.FacingUp;
                }
                else
                {
                    fishStates &= ~States.FacingUp;
                }
                JoystickPush = context.ReadValue<Vector2>();
            }
            else
            {
                fishStates &= ~States.Swimming;
            }
        }
    }

    void Accelerate()
    {
        if (fishStates.HasFlag(Fish.States.Swimming) && JoystickPush.x != 0f && speed.x < fastSwimSpeed)
        {
            speed.x += acceleration * Time.deltaTime;
        }
        else
        {
            speed.x -= acceleration / 2 * Time.deltaTime;
        }
        if (fishStates.HasFlag(Fish.States.Swimming) && JoystickPush.y != 0f && speed.y < fastSwimSpeed)
        {
            speed.y += acceleration * Time.deltaTime;
        }
        else
        {
            speed.y -= acceleration / 2 * Time.deltaTime;
        }

        if (speed.x < 0f)
        {
            speed.x = 0f;
        }
        if (speed.y < 0f)
        {
            speed.y = 0f;
        }

        if (Mathf.Abs(JoystickPush.x) < 0.5f)
        {
            if (speed.x > slowSwimSpeed)
            {
                speed.x -= acceleration / 2 * Time.deltaTime;
            }
        }
        if (Mathf.Abs(JoystickPush.y) < 0.5f)
        {
            if (speed.y > slowSwimSpeed)
            {
                speed.y -= acceleration / 2 * Time.deltaTime;
            }
        }
    }

    void Move()
    {
        movement.y *= speed.y * Time.deltaTime;
        movement.x *= speed.x * Time.deltaTime;
        movement += currentPush * Time.deltaTime;
        characterController.Move(movement);
    }

    void AddMovementSwimming()
    {
        movement.x = JoystickPush.x;
        movement.y = JoystickPush.y;
    }

    public void InputBoost(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            if (!fishStates.HasFlag(States.BoostingX) && !fishStates.HasFlag(States.BoostingY))
            {
                DashSound();
                fishStates |= States.CanBoost;
            }
        }
    }

    public void InputSwitch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (InputsManager.Instance.switchCooldown <= 0)
            {
                if (CheckActive())
                {
                    if (!fishStates.HasFlag(States.BoostingX) && !fishStates.HasFlag(States.BoostingY))
                    {
                        AudioManager.Instance.SwitchMusic();
                        speed = Vector2.zero;
                        fishStates &= ~States.Swimming;
                        GameManager.Instance.player.playerStates |= Player.States.Active;
                        fishStates &= ~States.Active;
                        InputsManager.Instance.switchCooldown = 0.5f;
                    }
                }
            }
        }
    }

    void Boost()
    {
        if (fishStates.HasFlag(Fish.States.CanBoost))
        {
            if (JoystickPush != Vector2.zero)
            {
                speed.x = BoostForce;
                speed.y = BoostForce;
                fishStates &= ~States.CanBoost;
            }
        }
    }
    
    void CheckBoosting()
    {
        if (speed.x > fastSwimSpeed + 1)
        {
            fishStates |= States.BoostingX;
        }
        else
        {
            fishStates &= ~States.BoostingX;
        }
        if (speed.y > fastSwimSpeed + 1)
        {
            fishStates |= States.BoostingY;
        }
        else
        {
            fishStates &= ~States.BoostingY;
        }
    }

    bool CheckActive()
    {
        return fishStates.HasFlag(States.Active);
    }
}
