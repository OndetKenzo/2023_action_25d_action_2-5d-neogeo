using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public Vector3 spawnPositionPlayer;
    public Vector3 spawnPositionFish;
    public CharacterController playerPos;
    public CharacterController fishPos;
    public bool levelEnded;
    public bool paused;
    public PauseMenu pauseMenu;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("No instance of GameManager");
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }
        instance = this;
    }
    public int fps_Maximum;
    [SerializeField] public float gravity;
    [SerializeField] public float gravityScale;
    [SerializeField ]public Player player;
    [SerializeField] public Fish fish;
    public List<GameObject> ennemies;
    public GameObject[] collectibles;
    public int maxCollectibles;

    // Start is called before the first frame update
    void Start()
    {
        PassInfoVolume.Instance.ChangeVolumeMusic(PassInfoVolume.Instance.relativeVolumeMusic);
        PassInfoVolume.Instance.ChangeVolumeSFX(PassInfoVolume.Instance.relativeVolumeSFX);

        Application.targetFrameRate = fps_Maximum;
        spawnPositionPlayer = player.transform.position;
        GameObject[] ennemiesP = GameObject.FindGameObjectsWithTag("EnemyP");
        GameObject[] ennemiesS = GameObject.FindGameObjectsWithTag("EnemyS");
        collectibles = GameObject.FindGameObjectsWithTag("Collectibles");
        foreach (GameObject enemy in ennemiesP)
        {
            ennemies.Add(enemy);
        }
        foreach (GameObject enemy in ennemiesS)
        {
            ennemies.Add(enemy);
        }
        maxCollectibles = collectibles.Length;
    }
    [SerializeField]
    private UpdateHUD Hud;
    [HideInInspector]
    public UnityEvent<int> OnScoreUpdate;
    private int mScore = 0;
    public int Score
    {
        get
        {
            return mScore;
        }
        set
        {
            mScore = value;
            OnScoreUpdate.Invoke(mScore);
        }
    }
    public void IncrScore(int newValue)
    {
        Score += newValue;
    }

    public void UpdateScore()
    {
        Hud.UpdateText(Score);
    }
    // Update is called once per frame
    void Update()
    {
        if (player.isDead)
        {
            if(player.hook != null)
            {
                Destroy(player.hook.gameObject);
            }
            playerPos.transform.position = spawnPositionPlayer;
            player.getGrappinInput = false;
            player.findSomething = false;
            player.launch = false;
            player.once = false;
            player.reach = false;
            player.velocity = 0.8f;
            player.playerStates &= ~Player.States.Grappled;
            player.isDead = false;
            playerPos.enabled = false;
            playerPos.enabled = true;
            player.fishSwitchPoint = null;
            for (int i = 0; i < ennemies.Count; i++)
            {
                ennemies[i].SetActive(true);
            }
        }
        if (fish.isDead)
        {
            fish.movement = Vector3.zero;
            fish.speed = Vector2.zero;
            fish.currentPush = Vector3.zero;
            fishPos.transform.position = spawnPositionFish;
            fish.isDead = false;
            fishPos.enabled = false;
            fishPos.enabled = true;
        }
        if(levelEnded)
        {
            InputsManager.Instance.inputs.enabled = false;
        }
        else
        {
            InputsManager.Instance.inputs.enabled = true;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            playerPos.transform.position = spawnPositionPlayer;
            fishPos.transform.position = spawnPositionFish;
        }
    }

    public void InputPause(InputAction.CallbackContext context)
    {
        if (player.playerStates.HasFlag(Player.States.Grounded))
        {
            if (pauseMenu != null)
            {
                if (context.started)
                {
                    paused = !paused;
                    AudioManager.Instance.PausedMusic(paused);
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[3]);
                    if (paused)
                    {
                        Time.timeScale = 0;
                        InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("UI");
                        pauseMenu.gameObject.SetActive(true);
                    }
                    else
                    {
                        pauseMenu.ResetValue();
                        Time.timeScale = 1f;
                        InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("Player");
                        pauseMenu.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
