using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public List<Button> buttonList;
    public int selectedIndex;
    public Slider selectedSlider;
    public Slider sfxSlider;
    public  Slider musicSlider;
    public Image selectionIndicator;

    private void Start()
    {

    }

    public void InputNavMenu(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (selectedSlider != null)
            {
                if (Mathf.Abs(context.ReadValue<Vector2>().x) > 0.5f)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[2]);
                    if (context.ReadValue<Vector2>().x > 0)
                    {
                        selectedSlider.value += 0.1f;
                    }
                    else
                    {
                        selectedSlider.value -= 0.1f;
                    }
                    if (selectedSlider.name == "SFXVolumeSlider")
                    {
                        PassInfoVolume.Instance.ChangeVolumeSFX(selectedSlider.value);
                    }
                    if (selectedSlider.name == "MusicVolumeSlider")
                    {
                        PassInfoVolume.Instance.ChangeVolumeMusic(selectedSlider.value);
                    }
                }
            }
            else
            {
                if (Mathf.Abs(context.ReadValue<Vector2>().y) > 0.5f)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[2]);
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
            }
        }
    }

    public void InputConfirmMenu(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[1]);
            if (selectedSlider != null)
            {
                selectedSlider = null;
            }
            else
            {
                switch (selectedIndex)
                {
                    case 0:
                        AudioManager.Instance.PausedMusic(false);
                        GameManager.Instance.paused = false;
                        ResetValue();
                        Time.timeScale = 1f;
                        InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("Player");
                        this.gameObject.SetActive(false);
                        break;
                    case 1:
                        AudioManager.Instance.PausedMusic(false);
                        GameManager.Instance.paused = false;
                        ResetValue();
                        Time.timeScale = 1f;
                        InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("Player");
                        this.gameObject.SetActive(false);
                        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                        break;
                    case 2:
                        selectedSlider = sfxSlider;
                        break;
                    case 3:
                        selectedSlider = musicSlider;
                        break;
                    case 4:
                        GameManager.Instance.paused = false;
                        ResetValue();
                        Time.timeScale = 1f;
                        InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("UI");
                        this.gameObject.SetActive(false);
                        SceneManager.LoadScene("StartMenu");
                        break;
                }
            }
        }
    }

    public void InputCancelMenu(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx[0]);
            if (selectedSlider != null)
            {
                selectedSlider = null;
            }
            else
            {
                AudioManager.Instance.PausedMusic(false);
                GameManager.Instance.paused = false;
                ResetValue();
                Time.timeScale = 1f;
                InputsManager.Instance.inputs.currentActionMap = InputsManager.Instance.inputs.actions.FindActionMap("Player");
                this.gameObject.SetActive(false);
            }
        }
    }

    public void ResetValue()
    {
        selectedIndex = 0;
        selectedSlider = null;
    }


    private void Update()
    {
        selectionIndicator.transform.position = buttonList[selectedIndex].transform.position;
    }
}
