using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Valve.VR;


public class Tutorial : MonoBehaviour
{

    public GameObject tutorialPanel;
    public Text text;

    public Camera camera;
    public GameObject tileSelectionUI;
    public static bool tileSelected = false;
    public static bool tileChanged = false;
    public Camera[] hmdTransforms;
    public GameObject tooltip;


    // Start is called before the first frame update
    void Start()
    {
        tutorialPanel.SetActive(false);
        tooltip.SetActive(true);
        if (hmdTransforms[0].gameObject.activeInHierarchy){
            camera = hmdTransforms[0];
        } else{
            camera = hmdTransforms[1];
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || SteamVR_Actions._default.GrabGrip.GetStateUp(SteamVR_Input_Sources.Any))
        {
           
            if (tutorialPanel.activeSelf == true){
                tutorialPanel.SetActive(false);
                tooltip.SetActive(true);
            } else {
                tutorialPanel.SetActive(true);
                tooltip.SetActive(false);
            }
        }
    }

    void OnEnable() {
        StartCoroutine(BeginTutorial());
    }


    IEnumerator BeginTutorial()
    {
        yield return StartCoroutine(LookAround());
        yield return new WaitForSeconds(3);
        yield return StartCoroutine(Teleport());
        yield return StartCoroutine(OpenTileSelectionUI());
        yield return StartCoroutine(SelectTile());
        yield return StartCoroutine(ChangeTile());
        yield return StartCoroutine(Complete());

    }
    IEnumerator LookAround()
    {
        text.text = "Welcome to the Virtual Showroom. A virtual setting where you can visualize a selection of Tiles. Start by taking a look around";
        Quaternion prevRotation = camera.transform.rotation;
        while (prevRotation == camera.transform.rotation){
            yield return null;
        }
    }

    IEnumerator Teleport()
    {
        text.text = "Teleport to a different location by using the Joystick";
        Vector3 prevLocation = camera.transform.position;
        while (prevLocation == camera.transform.position){
            yield return null;
        }
    }

    IEnumerator OpenTileSelectionUI()
    {
        bool btnPressed = false;
        text.text = "Open up the TileSelection Menu by pressing the Menu button (A or X)";

        while (tileSelectionUI.activeSelf == false || btnPressed == false){
            yield return null;
            if (Input.GetKeyDown(KeyCode.A) || SteamVR_Actions._default.ToggleMenu.GetStateUp(SteamVR_Input_Sources.Any)){
                btnPressed = true;
            }
        }
    }

    IEnumerator SelectTile()
    {
        tileSelected = false;
        text.text = "Choose a Tile, you wish to see displayed";
        while (tileSelected == false){
            yield return null;
        }
    }

    IEnumerator ChangeTile()
    {
        tileChanged = false;
        text.text = "Apply the selected tile on a available tile spot by using the trigger button";
        while (tileChanged == false){
            yield return null;
        }
    }

    IEnumerator Complete()
    {
        text.text = "Congratulations, you have completed the Tutorial.";
        yield return null;
    }

    
}
