using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [System.Flags] public enum States
    {
        Default = 0,
        Active = 1 << 0,
        AirBorne = 1 << 1,
        Grounded = 1 << 2,
        FacingRight = 1 << 3,
        FacingLeft = 1 << 4,
        LookingUp = 1 << 5,
        LookingDown = 1 << 6,
        Walking = 1 << 7,
        CanJump = 1 << 8,
        CanMove = 1 << 9,
        Grappled = 1 << 11,
        Spotted = 1 << 12,
    }

    [SerializeField] public float runningSpeed;
    [SerializeField] public float walkingSpeed;
    public ParticleSystem Dust;
    public float speed;
    public float speedWhileGrappled;
    [SerializeField] public float acceleration;
    [SerializeField] public float deceleration;
    public float velocity;
    [SerializeField] public float jumpForce;
    public Vector3 movement;
    public float horizontalJoystickPush;
    public float verticalJoystickPush;
    public CharacterController characterController;
    [SerializeField] public States playerStates;
    public GameObject killableEnemy;
    public FishSwitchPoint fishSwitchPoint;

    PlayerGrounded playerGroundedBehavior;
    PlayerAirborne playerAirborneBehavior;
    PlayerGrappled playerGrappledBehavior;

    public float momentumSpeed;
    public float momentumVelocity;
    public float momentumDir;
    public bool isDead;
    public float baseZ;

    public GameObject ReticuleRotation, reticule;
    public Hook hookPrefab;
    public Hook hook;
    public StaticGuard enemyS;
    public PatrolGuard enemyP;
    public Vector3 oldRotation, targetPosition;
    public bool getGrappinInput;
    public bool findSomething;
    public bool onceLand;
    public float RaycastDistance = 5;
    public float coolDownCount = 0;
    public float coolDown;
    public float coolDownStep;
    public bool launch;
    public bool once = false;
    public Vector3 basePosition;
    public bool reach;
    public float maxHeight;

    public AudioSource jump;
    public AudioSource land;
    public AudioSource run;
    public AudioSource throwing;
    public AudioSource succion;

    public AudioClip[] landClip;
    public AudioClip[] runClip;
    public AudioClip[] throwClip;
    public AudioClip[] succionClip;
    private void Awake()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        coolDownStep = 0.4f;
        baseZ = transform.position.z;
        characterController = GetComponent<CharacterController>();
        velocity = 0f;
        playerAirborneBehavior = this.AddComponent<PlayerAirborne>();
        playerGroundedBehavior = this.AddComponent<PlayerGrounded>();
        playerGrappledBehavior = this.AddComponent<PlayerGrappled>();
    }
    public void PlaySFX(AudioSource audioSource)
    {
        audioSource.Play();
    }
    public void RunSound()
    {
        if (coolDownStep <= 0)
        {
            run.clip = runClip[Random.Range(0, 4)];
            PlaySFX(run);
            coolDownStep = 0.4f;
        }
    }
    public void LandSound()
    {
        land.clip = landClip[Random.Range(0, 2)];
        PlaySFX(land);
    }
    public void SuccionSound()
    {
        succion.clip = succionClip[Random.Range(0, 2)];
        PlaySFX(succion);
    }
    public void ThrowingSound()
    {
        throwing.clip = throwClip[Random.Range(0, 2)];
        PlaySFX(throwing);
    }
    // Update is called once per frame
    void Update()
    {
        if (CheckActive() && !isDead)
        {
            coolDownCount += Time.deltaTime;
            CheckGrappled();
            CheckSFX();
            Rotate();
            if (!launch)
            {
                if (playerStates.HasFlag(States.Grounded))
                {
                    playerGroundedBehavior.UpdateGrounded(this);
                    maxHeight = 0;
                }
                if (playerStates.HasFlag(States.AirBorne))
                {
                    playerAirborneBehavior.UpdateAirborne(this);
                }
                Targetting();
                Retract();
            }
            if (playerStates.HasFlag(States.Grappled))
            {
                playerGrappledBehavior.UpdateGrappled(this);
            }
            CheckGrounded();
            transform.position = new Vector3(transform.position.x, transform.position.y, baseZ);
        }
    }
    public void CheckSFX()
    {
        if(playerStates.HasFlag(States.Walking) && playerStates.HasFlag(States.Grounded))
        {
            RunSound();
            coolDownStep -= Time.deltaTime;
        }
        if (playerStates.HasFlag(States.Grappled))
        {
            SuccionSound();
        }
    }
    void Targetting()
    {
        if (!getGrappinInput)
        {
            float horizontalInput = horizontalJoystickPush;
            float verticalInput = verticalJoystickPush;

            if (verticalInput == 0 && horizontalInput == 0)
            {
                ReticuleRotation.transform.rotation = Quaternion.Euler(0f, 0f, oldRotation.z);
            }
            else
            {
                float angleRadians = Mathf.Atan2(verticalInput, horizontalInput);

                float angleDegrees = angleRadians * Mathf.Rad2Deg;

                if (angleDegrees > 180f)
                {
                    angleDegrees -= 360f;
                }
                else if (angleDegrees < -180f)
                {
                    angleDegrees += 360f;
                }

                ReticuleRotation.transform.rotation = Quaternion.Euler(0f, 0f, angleDegrees);

                oldRotation = new Vector3(0f, 0f, angleDegrees);
            }
        }
    }

    public void Retract()
    {
        if (!findSomething)
        {
            if (!once)
            {
                basePosition = transform.position;
                once = true;
            }
            transform.position = basePosition;
            getGrappinInput = false;
            once = false;
            reach = false;
            launch = false;
        }
    }

    public void InputCast(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (hook == null)
            {
                if (coolDownCount >= coolDown)
                {
                    ThrowingSound();
                    getGrappinInput = true;
                    hook = Instantiate(hookPrefab, transform.position, Quaternion.Euler(0f, 0f, oldRotation.z));
                    launch = true;
                    coolDownCount = 0f;
                }
            }                   
        }
        if (context.canceled)
        {
            if (hook != null)
            {
                getGrappinInput = false;
                findSomething = false;
                launch = false;
                once = false;
                reach = false;
                velocity = 0.8f;
                playerStates &= ~States.Grappled;
                if(hook.staticGuardTouched)
                {
                    hook.enemyS.isGrappled = false;
                }
                if(hook.patrolGuardTouched)
                {
                    hook.enemyP.isGrappled = false;
                }
                Destroy(hook.gameObject);
                coolDownCount = 0f;
            }
        }
    }

    void CheckGrappled()
    {
        if(findSomething)
        {
            playerStates |= States.Grappled;
            coolDownCount = 0f;
        }
        else
        {
            playerStates &= ~States.Grappled;
        }
    }

    void Rotate()
    {
        Vector3 rotate = Vector3.zero;
        if (playerStates.HasFlag(States.FacingLeft))
        {
            rotate.y = -90;
        }
        else
        {
            rotate.y = 90;
        }
        transform.localRotation = Quaternion.Euler(rotate);
    }

    public void InputHorizontal(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            if (playerStates.HasFlag(States.CanMove))
            {
                InputHorizontalMove(context);
            }
        }
    }

    void InputHorizontalMove(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            if (context.ReadValue<Vector2>().x != 0)
            {
                playerStates |= States.Walking;
                if (context.ReadValue<Vector2>().x < 0f)
                {
                    playerStates &= ~States.FacingRight;
                    playerStates |= States.FacingLeft;
                    ActivateParticleSystem(true);
                }
                if (context.ReadValue<Vector2>().x > 0f)
                {
                    playerStates &= ~States.FacingLeft;
                    playerStates |= States.FacingRight;
                    ActivateParticleSystem(true);
                }
                horizontalJoystickPush = context.ReadValue<Vector2>().x;
            }
            else
            {
                playerStates &= ~States.Walking;
                ActivateParticleSystem(false);
            }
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

    public void InputJump(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            if (context.performed)
            {
                if (!playerStates.HasFlag(States.AirBorne) && !playerStates.HasFlag(States.Grappled))
                {
                    PlaySFX(jump);
                    playerStates |= States.CanJump;
                }
            }
        }
    }

    void InputLookUpDown(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            verticalJoystickPush = context.ReadValue<Vector2>().y;
            if (context.ReadValue<Vector2>().y > 0)
            {
                playerStates &= ~States.LookingDown;
                playerStates |= States.LookingUp;
            }
            else
            {
                playerStates &= ~States.LookingUp;
                if (context.ReadValue<Vector2>().y < 0)
                {
                    playerStates |= States.LookingDown;
                }
                else
                {
                    playerStates &= ~States.LookingDown;
                }
            }
        }
    }

    public void InputVertical(InputAction.CallbackContext context)
    {
        if (CheckActive())
        {
            InputLookUpDown(context);
        }
    }

    public void InputSwitch(InputAction.CallbackContext context)
    {
        if (fishSwitchPoint != null)
        {
            if (context.performed)
            {
                if (InputsManager.Instance.switchCooldown <= 0)
                {
                    if (CheckActive())
                    {
                        if (playerStates.HasFlag(States.Grounded))
                        {
                            AudioManager.Instance.SwitchMusic();
                            speed = 0;
                            playerStates &= ~States.Walking;
                            GameManager.Instance.fish.fishStates |= Fish.States.Active;
                            playerStates &= ~States.Active;
                            InputsManager.Instance.switchCooldown = 0.5f;

                            if(fishSwitchPoint.fishSpawnPoint.transform.position != GameManager.Instance.spawnPositionFish)
                            {
                                GameManager.Instance.fish.transform.position = fishSwitchPoint.fishSpawnPoint.transform.position;
                                GameManager.Instance.spawnPositionFish = fishSwitchPoint.fishSpawnPoint.transform.position;
                            }
                        }
                    }
                }
            }
        }
    }

    void CheckGrounded()
    {
        if(!playerStates.HasFlag(States.Grappled))
        {
            if (characterController.isGrounded)
            {
                if (!onceLand)
                {
                    LandSound();
                    onceLand = true;
                }
                playerStates &= ~States.AirBorne;
                playerStates |= States.Grounded;
            }
            else
            {
                onceLand = false;
                playerStates &= ~States.Grounded;
                playerStates |= States.AirBorne;
            }
        }
    }

    bool CheckActive()
    {
       return playerStates.HasFlag(States.Active);
    }
}
