using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public List<Button> buttonList;
    public int selectedIndex;
    public Image selectionIndicator;

    public void NavMenu(float inputVerticalNav)
    {
        if (Mathf.Abs(inputVerticalNav) > 0.5f)
        {
            if (inputVerticalNav > 0)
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
    public void ConfirmMenu()
    {
        switch (selectedIndex)
        {
            case 0:
                GoToLvl1();
                break;
            case 1:
                GoToLvl2();
                break;
            case 2:
                GoToLvl3();
                break;
            case 3:
                GoToLvl4();
                break;
            case 4:
                GoToLvl5();
                break;
            case 5:
                GoToLvl6();
                break;
            case 6:
                Back();
                break;
        }
    }
    public void CancelMenu()
    {
        MenuManager.Instance.indexMenu = 0;
        this.gameObject.SetActive(false);
        MenuManager.Instance.gameObject.SetActive(true);
    }
    private void Update()
    {
        selectionIndicator.transform.position = buttonList[selectedIndex].transform.position;
    }
    public void GoToLvl1()
    {
        SceneManager.LoadScene("Level_1_Valentin");
    }
    public void GoToLvl2()
    {
        SceneManager.LoadScene("Level_Seb_Valerie");
    }
    public void GoToLvl3()
    {
        SceneManager.LoadScene("Level_3_Theobald");
    }
    public void GoToLvl4()
    {
        SceneManager.LoadScene("Level4_Laura");
    }
    public void GoToLvl5()
    {
        SceneManager.LoadScene("Level5_Thomas");
    }
    public void GoToLvl6()
    {
        SceneManager.LoadScene("Level6");
    }
    public void Back()
    {
        MenuManager.Instance.indexMenu = 0;
        gameObject.SetActive(false);
        MenuManager.Instance.gameObject.SetActive(true);
    }
}
