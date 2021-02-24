/* SceneHandler.cs*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valve.VR.Extras;

public class SceneHandler : MonoBehaviour
{

    public static Material selectedTile;
    public static Vector2 tileSize;
    public static Material[] materials;
    public GameObject button;
    private GameObject content;
    private float StartPosY;
    private float cellWidth;
    private float cellHeight;
    private float windowWidth;

    void Awake()
    {

        materials = Resources.LoadAll<Material>("Tiles/");
        content = GameObject.Find("Content");
        Shader shader  = Shader.Find("UI/Default");
        selectedTile = null;


        foreach (Material m in materials)
        {
            //Debug.Log(m);
            Material m1 = new Material(m);
            m1.shader = shader;
            button.GetComponentsInChildren<Image>()[1].material = m1;
            button.GetComponentInChildren<Text>().text = m.name;
            button.GetComponent<ButtonMaterial>().tile = m;
            GameObject nButton = Instantiate(button, new Vector3(0, 0, 0), Quaternion.identity);
            nButton.transform.SetParent(content.transform, false);
        }
    }
}

   