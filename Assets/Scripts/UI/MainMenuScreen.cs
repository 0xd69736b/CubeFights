using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuScreen : MonoBehaviour
{
    [SerializeField]
    private GameObject root;

    public void OnPlayBtnClick()
    {
        //Hide();
        GameManager.Instance.StartGame();
    }

    public void OnExitBtnClick()
    {
        Application.Quit();
    }

    public void Show()
    {
        root.SetActive(true);
    }

    public void Hide()
    {
        root.SetActive(false);
    }
}
