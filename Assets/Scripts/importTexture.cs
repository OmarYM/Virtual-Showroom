using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using SFB;

public class importTexture : MonoBehaviour
{

    // Create an instance of SubstanceGraph
    public Substance.Game.SubstanceGraph mySubstance;
    public List<Texture2D> textures;
    [SerializeField] private string tileName = "test";
    private string newFolderPath;
    private string[] maps = {"_BaseColorMap", "_HeightMap", "_MaskMap" , "_NormalMap"};
    [SerializeField] private TileData _TileData = new TileData();

    public void importTile(){
        // Open file with filter
        var extensions = new [] {
            new ExtensionFilter("Image Files", "PNG", "JPG", "JPEG", "TIFF", "BMP", "PSD")};
        
        var paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", extensions, true);
        if (paths.Length > 0) {
            var loader = new WWW(new System.Uri(paths[0]).AbsoluteUri);
            mySubstance.SetInputTexture("input", loader.texture);

            // queue for render
            mySubstance.QueueForRender();
            //render all substances async
            mySubstance.RenderAsync();
            Debug.Log("Done");
            textures = mySubstance.GetGeneratedTextures();

            CreateFolder();
            SaveTextures();
            saveTileData();
        }
    }

    // [MenuItem("GameObject/Create Material")]
    // void CreateMaterial()
    // {
    //     Object[] generatedTextures = Resources.LoadAll("test", typeof(Texture2D));
    //     // Create a Tile material asset
    //     Material material = new Material(Shader.Find("HDRP/LitTessellation"));

    //     //material = mySubstance.material;
    //     //  foreach (var t in generatedTextures)
    //     //   {
    //     //       Debug.Log(t.name);
            
    //     //   }
    //      for (int i = 0; i < generatedTextures.Length; i++){
    //          material.SetTexture(maps[i], (Texture2D)generatedTextures[i]);
    //          Debug.Log("set" + maps[i]);
    //      }
    //     //material.SetTexture(maps[0],testTex);
    //     string fileName = "Assets/Tiles/" + tileName + ".mat";
    //     AssetDatabase.CreateAsset(material, fileName);
    //     Debug.Log("Material Created");

    // }

    void CreateFolder()
    {
        
        Debug.Log(Application.persistentDataPath);
        Debug.Log(Application.streamingAssetsPath);
        Debug.Log(Application.dataPath);
        // string guid = AssetDatabase.CreateFolder(Application.dataPath + "/Tiles", tileName);
        // newFolderPath = AssetDatabase.GUIDToAssetPath(guid);
        //Create a new folder to store the generated textures
        newFolderPath = Application.dataPath + "/Tiles/" + tileName;
        if (!System.IO.Directory.Exists(newFolderPath))
         {
             System.IO.Directory.CreateDirectory(newFolderPath);
         }
    }

    void SaveTextures()
    {
        foreach (Texture2D t in textures)
        {   
            Debug.Log(t.name);
            if (t.name.Contains("baseColor"))
            {
                byte[] texBytes = t.EncodeToPNG();
                File.WriteAllBytes(newFolderPath + "/" + tileName + maps[0] + ".png" , texBytes);
            } else if (t.name.Contains("height")){
                byte[] texBytes = t.EncodeToPNG();
                File.WriteAllBytes(newFolderPath + "/" + tileName + maps[1] + ".png" , texBytes);
            } else if (t.name.Contains("mask")){
                byte[] texBytes = t.EncodeToPNG();
                File.WriteAllBytes(newFolderPath + "/" + tileName + maps[2] + ".png" , texBytes);
            } else if (t.name.Contains("normal")){
                byte[] texBytes = t.EncodeToPNG();
                File.WriteAllBytes(newFolderPath + "/" + tileName + maps[3] + ".png" , texBytes);
            }
        }
    }

    // IEnumerator LoadTextures()
    // {
    //     string[] texturePaths = Directory.GetFiles(newFolderPath, "*.png");
    //     Debug.Log(texturePaths.Length);
    //     for (int i = 0; i < texturePaths.Length; i++)
    //     {
    //         Debug.Log(texturePaths[i]);
    //         WWW www = new WWW("C:/Users/Kenan/OneDrive/Documents/YORK_YEAR4/Game_Projects/AR/Tile_Management/Assets/Tiles/test/BitmapToMat - baseColor.png");
    //         yield return www;
    //         generatedTextures.Add(www.texture);
    //     }

    // }
    void saveTileData()
    {
        _TileData.tileName = tileName;
        _TileData.texturesFolder = newFolderPath;
        string tile = JsonUtility.ToJson(_TileData);
        Debug.Log(tile);
        System.IO.File.WriteAllText(newFolderPath + "/" + tileName + ".json", tile);
    }
    
}
[System.Serializable]
public class TileData{
    public string tileName;
    [TextArea(15,20)]
    public string description;

    // Size of the tiles
    public int width;
    public int height;
    public string color;
    public string series;
    public string finish;
    public string texturesFolder;
    public string cardPath;
}

