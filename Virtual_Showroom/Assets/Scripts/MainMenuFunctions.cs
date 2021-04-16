using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Valve.VR;

public class MainMenuFunctions : MonoBehaviour
{
    private const string SHOWROOM_NAME = "Showroom";
    public void EnterShowroom()
    {
        //Handled by SteamVR_LoadLevel Instead
        Debug.Log("Entering Showroom...");
        //Begin(SHOWROOM_NAME);
        //SceneManager.LoadScene("Showroom");
    }
     private void Begin(string levelName,
            bool showGrid = false, float fadeOutTime = 0.5f,
            float r = 0.0f, float g = 0.0f, float b = 0.0f, float a = 1.0f)
    {
        var loader = new GameObject("loader").AddComponent<MySteamVR_LoadLevel>();
        loader.levelName = levelName;
        loader.showGrid = showGrid;
        loader.fadeOutTime = fadeOutTime;
        loader.backgroundColor = new Color(r, g, b, a);
        
        loader.loadAsync = false;
        loader.postLoadSettleTime = 10.0f;

        loader.Trigger();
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
