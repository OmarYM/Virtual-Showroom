using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using SFB;
using TMPro;

public class importTexture : MonoBehaviour
{

    // Create an instance of SubstanceGraph
    public Substance.Game.SubstanceGraph mySubstance;
    public List<Texture2D> textures;
    private Texture2D originalTex;
    [SerializeField] private string tileName = "test";
    private string tileSize;
    private string newFolderPath;
    private string[] maps = {"_BaseColorMap", "_HeightMap", "_MaskMap" , "_NormalMap"};
    private TileData _TileData = new TileData();

    public GameObject series, description, color, style, size, finish;

    public GameObject error;

    public GameObject textureForm;

    public GameObject addButton;

    public void importTile()
    {
        textures = new List<Texture2D>();
        StartCoroutine(importT());
    }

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
            if (t.name.Contains("baseColor") || t.name.Contains(maps[0]))
            {
                //byte[] texBytes = t.EncodeToPNG();
                //File.WriteAllBytes(newFolderPath + "/" + tileName + maps[0] + ".png" , texBytes);
                t.name = tileName + maps[0];
                // Debug.Log(t.wrapMode);
                // t.wrapMode = TextureWrapMode.Repeat;
                mySubstance.Bake(t,newFolderPath + "/");
            } else if (t.name.Contains("height") || t.name.Contains(maps[1])){
                // byte[] texBytes = t.EncodeToPNG();
                // File.WriteAllBytes(newFolderPath + "/" + tileName + maps[1] + ".png" , texBytes);
                t.name = tileName + maps[1];
                // Debug.Log(t.wrapMode);
                // t.wrapMode = TextureWrapMode.Repeat;
                mySubstance.Bake(t,newFolderPath + "/");
            } else if (t.name.Contains("mask") || t.name.Contains(maps[2])){
                // byte[] texBytes = t.EncodeToPNG();
                // File.WriteAllBytes(newFolderPath + "/" + tileName + maps[2] + ".png" , texBytes);
                t.name = tileName + maps[2];
                // Debug.Log(t.wrapMode);
                // t.wrapMode = TextureWrapMode.Repeat;
                mySubstance.Bake(t,newFolderPath + "/");
            } else if (t.name.Contains("normal") || t.name.Contains(maps[3])){
                // byte[] texBytes = t.EncodeToPNG();
                // File.WriteAllBytes(newFolderPath + "/" + tileName + maps[3] + ".png" , texBytes);
                t.name = tileName + maps[3];
                // Debug.Log(t.wrapMode);
                // t.wrapMode = TextureWrapMode.Repeat;
                mySubstance.Bake(t,newFolderPath + "/");
            }
        }

        // Save Original Scan
        byte[] tBytes = originalTex.EncodeToPNG();
        File.WriteAllBytes(newFolderPath + "/" + tileName + "_Original.jpg", tBytes);
    }

    void saveTileData()
    {
        _TileData.description = description.GetComponent<TMP_InputField>().text;
        _TileData.color = color.GetComponent<TMP_InputField>().text;
        _TileData.styles = style.GetComponent<TMP_Text>().text;
        _TileData.size = size.GetComponent<TMP_Text>().text;
        _TileData.finish = finish.GetComponent<TMP_Text>().text;
        _TileData.tileName = tileName;


        _TileData.texturesFolder = "Tiles/" + tileName;
        _TileData.dataPath = "Tiles/" + tileName + ".json";
        string tile = JsonUtility.ToJson(_TileData);
        Debug.Log(tile);
        System.IO.File.WriteAllText(Application.dataPath + "/Tiles/" + tileName + ".json", tile);
    }

    IEnumerator importT()
    {
        tileName = series.GetComponent<TMP_InputField>().text;
        tileSize = size.GetComponent<TMP_Text>().text;
        Debug.Log(tileName);

        if (tileName == ""){
            error.SetActive(true);
        } else {
            tileName += "-" + color.GetComponent<TMP_InputField>().text;

            // Open file with filter
            var extensions = new [] {
                new ExtensionFilter("Image Files", "PNG", "JPG", "JPEG", "TIFF", "BMP", "PSD")};
            
            var paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", extensions, true);
            if (paths.Length > 0) {
                var loader = new WWW(new System.Uri(paths[0]).AbsoluteUri);
                yield return loader;
                originalTex = loader.texture;
                mySubstance.SetInputTexture("input", originalTex);

                // Set Tile size ratio and tile offset
                if (tileSize == "20cm x 120cm"){    //1:6
                    mySubstance.SetInputInt("X_Amount",1);
                    mySubstance.SetInputInt("Y_Amount",6);
                    mySubstance.SetInputFloat("English_Pattern_Offset", 0.5f);
                } else if (tileSize == "26cm x 200cm") { //1:10
                    mySubstance.SetInputInt("X_Amount",1);
                    mySubstance.SetInputInt("Y_Amount",10);
                    mySubstance.SetInputFloat("English_Pattern_Offset", 0.5f);
                } else if (tileSize == "60cm x 120cm") { //3:6
                    mySubstance.SetInputInt("X_Amount",3);
                    mySubstance.SetInputInt("Y_Amount",6);
                    mySubstance.SetInputFloat("English_Pattern_Offset", 0.5f);
                } else if (tileSize == "120cm x 240cm"){ //6:12
                    mySubstance.SetInputInt("X_Amount",6);
                    mySubstance.SetInputInt("Y_Amount",12);
                    mySubstance.SetInputFloat("English_Pattern_Offset", 0.5f);
                } else if (tileSize == "120cm x 270cm") { //6:14
                    mySubstance.SetInputInt("X_Amount",6);
                    mySubstance.SetInputInt("Y_Amount",14);
                    mySubstance.SetInputFloat("English_Pattern_Offset", 0.5f);
                }
                // queue for render
                mySubstance.QueueForRender();
                //render all substances async
                mySubstance.RenderSync();

                yield return new WaitForSeconds(1);

                Debug.Log("Done");
                textures = mySubstance.GetGeneratedTextures();

                CreateFolder();
                SaveTextures();
                saveTileData();
                TileDisplay.instance.SpawnTileCell(_TileData);
                textureForm.SetActive(false);
                addButton.SetActive(true);
            }
        }
    }
    
}


