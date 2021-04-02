using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonMaterial : MonoBehaviour
{
    public Material tile;
    public Vector2 size;
    // Start is called before the first frame update
    void Start()
    {
        //GetComponent<Image>().material = tile;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setTile()
    {
        SceneHandler.selectedTile = tile;
        SceneHandler.tileSize = size;
        Tutorial.tileSelected = true;

        Debug.Log(SceneHandler.tileSize.ToString());
    }
}
