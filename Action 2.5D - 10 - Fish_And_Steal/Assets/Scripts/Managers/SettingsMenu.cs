using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider selectedSlider;
    public Slider sfxSlider;
    public Slider musicSlider;
    public List<Button> buttonList;
    public int selectedIndex;
    public Image selectionIndicator;

    private void Start()
    {
        
    }

    public void NavMenu(Vector2 inputNav)
    {
        if (selectedSlider != null)
        {
            if (Mathf.Abs(inputNav.x) > 0.5f)
            {
                if (inputNav.x > 0)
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
            if (Mathf.Abs(inputNav.y) > 0.5f)
            {
                if (inputNav.y > 0)
                {
                    if(selectedIndex > 0) 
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

    public void ConfirmMenu()
    {
        if (selectedSlider != null)
        {
            selectionIndicator.color = Color.blue;
            selectedSlider = null;
        }
        else
        {
            switch (selectedIndex)
            {
                case 0:
                    selectedSlider = musicSlider;
                    break;
                case 1:
                    selectedSlider = sfxSlider;
                    break;
                case 2:
                    Back();
                    break;
            }
        }
    }

    public void CancelMenu()
    {
        if (selectedSlider != null)
        {
            selectionIndicator.color = Color.cyan;
            selectedSlider = null;
        }
        else
        {
            MenuManager.Instance.indexMenu = 0;
            this.gameObject.SetActive(false);
            MenuManager.Instance.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        selectionIndicator.transform.position = buttonList[selectedIndex].transform.position;
    }

    public void Back()
    {
        MenuManager.Instance.indexMenu = 0;
        gameObject.SetActive(false);
        MenuManager.Instance.gameObject.SetActive(true);
    }
}
