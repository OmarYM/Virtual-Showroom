﻿/* SceneHandler.cs*/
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
    //public static List<Material> materials;
    public GameObject button;
    private GameObject content;
    private float StartPosY;
    private float cellWidth;
    private float cellHeight;
    private float windowWidth;

    void Awake()
    {
        StartCoroutine(handler());
        // materials = Resources.LoadAll<Material>("Tiles/");
        // //materials = GenerateMaterial.material_list;
        // content = GameObject.Find("Content");
        // Shader shader  = Shader.Find("UI/Default");
        // selectedTile = null;


        // foreach (Material m in materials)
        // {
        //     //Debug.Log(m);
        //     Material m1 = new Material(m);
        //     m1.shader = shader;
        //     button.GetComponentsInChildren<Image>()[1].material = m1;
        //     button.GetComponentInChildren<Text>().text = m.name;
        //     button.GetComponent<ButtonMaterial>().tile = m;
        //     GameObject nButton = Instantiate(button, new Vector3(0, 0, 0), Quaternion.identity);
        //     nButton.transform.SetParent(content.transform, false);
        // }
    }

    IEnumerator handler()
    {
        while (GenerateMaterial.loaded != true)
        {
            Debug.Log("Waiting");
            yield return null;
        }
        Debug.Log("Loaded");
        //materials = GenerateMaterial.material_list.ToArray();
        content = GameObject.Find("Content");
        Shader shader  = Shader.Find("UI/Default");
        selectedTile = null;


        foreach (Material m in materials)
        {
            //Debug.Log(m);
            Material m1 = new Material(m);
            m1.shader = shader;
            //button.GetComponentsInChildren<Image>()[1].material = m1;
            Texture2D t = (Texture2D) m1.GetTexture("_BaseColorMap");
            button.GetComponentsInChildren<Image>()[1].sprite = Sprite.Create(t, new Rect(0.0f, 0.0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100.0f);
            button.GetComponentInChildren<Text>().text = m.name;
            button.GetComponent<ButtonMaterial>().tile = m;
            GameObject nButton = Instantiate(button, new Vector3(0, 0, 0), Quaternion.identity);
            nButton.transform.SetParent(content.transform, false);
        }
    }
}

   