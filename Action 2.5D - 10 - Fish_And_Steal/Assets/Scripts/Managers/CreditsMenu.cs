using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CreditsMenu : MonoBehaviour
{
    public void CancelMenu()
    {
        Back();
    }
    public void ConfirmMenu()
    {
        Back();
    }
    public void Back()
    {
        MenuManager.Instance.indexMenu = 0;
        gameObject.SetActive(false);
        MenuManager.Instance.gameObject.SetActive(true);
    }
}
