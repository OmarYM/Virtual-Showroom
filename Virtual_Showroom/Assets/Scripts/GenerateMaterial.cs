using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;



public class GenerateMaterial : MonoBehaviour
{
   private string tileName = "Alpine";
    //public List<Texture2D> generatedTextures;
    private string[] maps = {"_BaseColorMap", "_HeightMap", "_MaskMap" , "_NormalMap"};
    private Material material;
    private List<TileData> tiles = new List<TileData>();
    [SerializeField]private List<Material> material_list;
    [SerializeField]private string[] tilePaths;
    public static bool loaded = false;


    // Start is called before the first frame update
    void Awake()
    {
        tilePaths = Directory.GetFiles(Application.dataPath.Substring(0,Application.dataPath.LastIndexOf("/")) + "/Tile_Management_Data/Tiles/", "*.json");
        foreach(string s in tilePaths)
        {
            Debug.Log(s);
        }
        

        foreach(string file in tilePaths){
            tiles.Add(readJson(file));
        }

        foreach(TileData tileData in tiles)
        {
            StartCoroutine(CreateMaterial(tileData.tileName));
        }  
        StartCoroutine(WaitTillMaterialsLoaded());
        

    }

    private TileData readJson(string file)
    {
        StreamReader reader = new StreamReader(file);
        string json = reader.ReadToEnd();
        return JsonUtility.FromJson<TileData>(json);
    }

    IEnumerator WaitTillMaterialsLoaded()
    {
        while (material_list.Count != tilePaths.Length){
            //Debug.Log(material_list.Count);
            yield return null;
        }
        Debug.Log("Done");
        SceneHandler.materials = material_list.ToArray();

        foreach (TileData tileData in tiles)
        {
            //generatedTextures = new List<Texture2D>();
            char[] separator = { 'm', 'x', ' ', 'c' };
            string[] size = tileData.size.Split(separator);
            Debug.Log(size[0] + "-" + size[5]);
            SceneHandler.sizes.Add(new Vector2(float.Parse(size[0]), float.Parse(size[5])));
        }

        loaded = true;
    }

    IEnumerator CreateMaterial(string name)
    {

        tileName = name;
        yield return StartCoroutine(LoadTextures(name));
        //yield return StartCoroutine(GetMaterial());
        
        
    }

    IEnumerator LoadTextures(string name)
    {
        List<Texture2D> generatedTextures = new List<Texture2D>();
        string[] texturePaths = Directory.GetFiles(Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/")) + "/Tile_Management_Data/Tiles/" + tileName, "*.png");
        //Debug.Log(texturePaths.Length);
        for (int i = 0; i < texturePaths.Length; i++)
        {
            WWW www = new WWW(texturePaths[i]);
            yield return www;
            Texture2D tex = www.texture;
            //Texture2D tex = new Texture2D(512,512,TextureFormat.RGBA32, true, true);
            //www.LoadImageIntoTexture(tex);
            if (texturePaths[i].Contains(maps[0]))
            {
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

        Debug.Log("generated textures: ");
        foreach(Texture2D t in generatedTextures)
        {
            Debug.Log(t.name);
        }

        yield return null;
        StartCoroutine(GetMaterial(generatedTextures,name));
    }

    IEnumerator GetMaterial(List<Texture2D> generatedTextures, string name)
    {
        // Create a Tile material asset
        material = new Material(Shader.Find("HDRP/LitTessellation"));
        material.name = name;

        foreach (Texture2D t in generatedTextures)
        {   
            if (t.name.Contains(maps[0]))
            {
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
        material_list.Add(material);
        Debug.Log("material_list: ");
        foreach(Material m in material_list)
        {
            Debug.Log(m.name);
        }
        
        yield return null;
    }
}
