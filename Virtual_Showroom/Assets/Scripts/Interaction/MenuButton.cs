using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
public class MenuButton : MonoBehaviour
{
    // a reference to the action
    public SteamVR_Action_Boolean MenuOpenClose;
    // a reference to the hand
    public SteamVR_Input_Sources handType;
    //reference to the canvas
    public GameObject canvas;
    void Start()
    {
        MenuOpenClose.AddOnStateUpListener(TriggerUp, handType);
    }
    public void TriggerUp(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
    {

        canvas.GetComponent<Canvas>().enabled = !canvas.GetComponent<Canvas>().enabled;
        //Debug.Log(canvas.GetComponent<Canvas>().enabled);
    }


    void Update()
    {
    }
}
