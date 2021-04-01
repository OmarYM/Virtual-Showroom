using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuFunctions : MonoBehaviour
{
    public void EnterShowroom()
    {
        //Handled by SteamVR_LoadLevel Instead
        //SceneManager.LoadScene("Showroom");

        Debug.Log("Entering Showroom...");
    }

    public void OpenTextureManager()
    {
        Debug.Log("Opening Texture Manager...");
    }

    /*
     * Closes the entire application
     */
    public void CloseApplication()
    {
        Debug.Log("Exit");
        Application.Quit();
    }

    /**Tutorial functions **/

    public void Return()
    {
       
    }


}
