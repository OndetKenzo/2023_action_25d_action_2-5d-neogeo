using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.VisualScripting;

public class MenuManager : MonoBehaviour
{
    private static MenuManager instance;
    public GameObject start;
    public GameObject quit;
    public SettingsMenu settings;
    public LevelMenu level;
    public CreditsMenu credit;

    public int indexMenu;

    float actionable = 0.1f;

    public List<Button> buttonList;
    public int selectedIndex;
    public Image selectionIndicator;

    public static MenuManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("No instance of MenuManager");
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

    private void Start()
    {
        PassInfoVolume.Instance.ChangeVolumeMusic(PassInfoVolume.Instance.relativeVolumeMusic);
        PassInfoVolume.Instance.ChangeVolumeSFX(PassInfoVolume.Instance.relativeVolumeSFX);
    }
    
    private void Update()
    {
        selectionIndicator.transform.position = buttonList[selectedIndex].transform.position;
        if (actionable > 0)
        {
            actionable -= Time.deltaTime;
        }
    }

    public void InputNavMenu(InputAction.CallbackContext context)
    {
        if (actionable <= 0)
        {
            if (context.started)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[2]);
                switch (indexMenu)
                {
                    case 0:
                        if (Mathf.Abs(context.ReadValue<Vector2>().y) > 0.5f)
                        {
                            if (context.ReadValue<Vector2>().y > 0)
                            {
                                if (selectedIndex > 0)
                                {
                                    selectedIndex = (selectedIndex - 1) % buttonList.Count;
                                }
                            }
                            else
                            {
                                selectedIndex = (selectedIndex + 1) % buttonList.Count;
                            }
                        }
                        break;
                    case 1:
                        level.NavMenu(context.ReadValue<Vector2>().y);
                        break;
                    case 2:
                        settings.NavMenu(context.ReadValue<Vector2>());
                        break;
                }
            }
        }
    }

    public void InputConfirmMenu(InputAction.CallbackContext context)
    {
        if (actionable <= 0)
        {
            if (context.started)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[1]);
                switch (indexMenu)
                {
                    case 0:
                        switch (selectedIndex)
                        {
                            case 0:
                                StartGame();
                                break;
                            case 1:
                                Levels();
                                break;
                            case 2:
                                Settings();
                                break;
                            case 3:
                                Credit();
                                break;
                            case 4:
                                QuitGame();
                                break;
                        }
                        break;
                    case 1:
                        level.ConfirmMenu();
                        break;
                    case 2:
                        settings.ConfirmMenu();
                        break;
                    case 3:
                        credit.ConfirmMenu();
                        break;
                }
                
            }
        }
    }

    public void InputCancelMenu(InputAction.CallbackContext context)
    {
        if (actionable <= 0)
        {
            if (context.started)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[0]);
                switch (indexMenu)
                {
                    case 1:
                        level.CancelMenu();
                        break;
                    case 2:
                        settings.CancelMenu();
                        break;
                    case 3:
                        credit.CancelMenu();
                        break;
                }

            }
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void Settings()
    {
        indexMenu = 2;
        gameObject.SetActive(false);
        settings.gameObject.SetActive(true);
    }
    public void Levels()
    {
        indexMenu = 1;
        gameObject.SetActive(false);
        level.gameObject.SetActive(true);
    }
    public void Credit()
    {
        indexMenu = 3;
        gameObject.SetActive(false);
        credit.gameObject.SetActive(true);
    }
}
