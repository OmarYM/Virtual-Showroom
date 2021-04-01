using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valve.VR.Extras;

public class PointerCollision : MonoBehaviour
{
    public SteamVR_LaserPointer laserPointer;

    void Awake()
    {
        laserPointer.PointerIn += PointerInside;
        laserPointer.PointerOut += PointerOutside;
        laserPointer.PointerClick += PointerClick;
    }

    public void PointerClick(object sender, PointerEventArgs e)
    {
        Button button = e.target.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.Invoke();
            Debug.Log("Button " + e.target.name + " was clicked");
            if (button.name.Equals("EnterVSButton"))
            {
                GameObject gObject = button.GetComponent<GameObject>();
                if(gObject != null && gObject.name.Equals("Transition"))
                {
                    Debug.Log("Transition found");
                    gObject.SetActive(true);
                }
            }
        }
        
       
    }

    public void PointerInside(object sender, PointerEventArgs e)
    {
        Button button = e.target.GetComponent<Button>();
        if (button != null)
        {
            button.OnSelect(null);
            Debug.Log("Button " + e.target.name + " was selected");
        }
    }

    public void PointerOutside(object sender, PointerEventArgs e)
    {

        Button button = e.target.GetComponent<Button>();
        if (button != null)
        {
            button.OnDeselect(null);
            Debug.Log("Button " + e.target.name + " was de-selected");
        }
    }
}