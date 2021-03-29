using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;


public class GenerateMaterial : MonoBehaviour
{
   private string tileName = "Alpine";
    public List<Texture2D> generatedTextures;
    private string[] maps = {"_BaseColorMap", "_HeightMap", "_MaskMap" , "_NormalMap"};
    public Material material;

    void Start()
    {
        StartCoroutine(CreateMaterial("Alpine"));
    }

    IEnumerator CreateMaterial(string name)
    {

        tileName = name;
        yield return StartCoroutine(LoadTextures());
        yield return StartCoroutine(GetMaterial());
        
        
    }

    IEnumerator LoadTextures()
    {
        string[] texturePaths = Directory.GetFiles(Application.dataPath.Substring(0, Application.dataPath.Length-7) + "/Tile_Management_Data/Tiles/" + tileName, "*.png");
        Debug.Log(texturePaths.Length);
        for (int i = 0; i < texturePaths.Length; i++)
        {
            Debug.Log(texturePaths[i]);
            WWW www = new WWW(texturePaths[i]);
            yield return www;
            Texture2D tex = www.texture;
            //Texture2D tex = new Texture2D(512,512,TextureFormat.RGBA32, true, true);
            //www.LoadImageIntoTexture(tex);
            if (texturePaths[i].Contains(maps[0]))
            {
                Debug.Log(maps[0]);
                tex.name = maps[0];
                
            } else if (texturePaths[i].Contains(maps[1])){
                tex.name = maps[1];

            } else if (texturePaths[i].Contains(maps[2])){
                tex.name = maps[2];
            } else if (texturePaths[i].Contains(maps[3])){
                tex.name = maps[3];
            }
            generatedTextures.Add(tex);
        }
        yield return null;
    }

    IEnumerator GetMaterial()
    {
        // Create a Tile material asset
        //material = new Material(Shader.Find("HDRP/LitTessellation"));

        foreach (Texture2D t in generatedTextures)
        {   
            Debug.Log(t.name);
            Debug.Log(t.GetType().ToString());
            if (t.name.Contains(maps[0]))
            {
                Debug.Log("0");
                material.SetTexture(maps[0], t);
            } else if (t.name.Contains(maps[1])){
                material.SetTexture(maps[1], t);

            } else if (t.name.Contains(maps[2])){
                material.SetTexture(maps[2], t);
                material.SetTexture("_OcculusionMap", t);

            } else if (t.name.Contains(maps[3])){
                material.SetTexture(maps[3], t);
            }
        }
        Debug.Log("Material Created");
        yield return null;
    }
}
