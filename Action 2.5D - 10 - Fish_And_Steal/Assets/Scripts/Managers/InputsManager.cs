using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputsManager : MonoBehaviour
{
    private static InputsManager instance;
    public static InputsManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("No instance of InputsManager");
            }
            return instance;
        }
    }

    public PlayerInput inputs;
    public bool controller = false;
    public float switchCooldown = 0f;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }
        instance = this;
        inputs = GetComponent<PlayerInput>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(Gamepad.all.Count > 0)
        {
            controller = true;
        }
        else
        {
            controller = false;
        }

        if(controller)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState= CursorLockMode.None;
            Cursor.visible = true;
        }
        if (switchCooldown > 0f)
        {
            switchCooldown -= Time.deltaTime;
        }
    }
}
