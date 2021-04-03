using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{

    public GameObject MainMenu;
    public GameObject subMenu;


    public void Open()
    {
        MainMenu.SetActive(false);
        subMenu.SetActive(true);
    }


    public void Close()
    {
        MainMenu.SetActive(true);
        subMenu.SetActive(false);
    }
}
