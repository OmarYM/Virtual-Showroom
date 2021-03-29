using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


public class TileDisplay : MonoBehaviour
{
    public static TileDisplay instance;
    [SerializeField] string[] tilePaths;
    public GameObject tileCellPrefab;
    public List<TileData> tiles = new List<TileData>();
    public GameObject tileInfo;
    public TMP_Text series, description, color, style, size, finish;
    public Image img;
    public GameObject remove;
    private Texture2D originalTex;


    void Start() {
        instance = this;
    }

    // Start is called before the first frame update
    void Awake()
    {
        tilePaths = Directory.GetFiles(Application.dataPath + "/Tiles/", "*.json");
        foreach(string file in tilePaths){
            tiles.Add(readJson(file));
        }

        foreach(TileData tileData in tiles)
        {
            SpawnTileCell(tileData);
        }  

    }

    public void SpawnTileCell(TileData tileData)
    {
        GameObject tileCell = Instantiate(tileCellPrefab, transform);

        Image tileImage = tileCell.transform.Find("Image").gameObject.transform.Find("TileImage").GetComponent<Image>();
        TextMeshProUGUI name = tileCell.transform.Find("Rectangle").gameObject.transform.Find("Name").GetComponent<TextMeshProUGUI>();

        //string imagePath = tileData.texturesFolder + "/" + tileData.tileName + "_Original.jpg";
        string imagePath = Application.dataPath + "/Tiles" + "/" + tileData.tileName + "/" + tileData.tileName + "_Original.jpg";
        Debug.Log(imagePath);
        StartCoroutine(LoadTextures(imagePath, tileImage));
        
        //tileImage.sprite = Sprite.Create(originalTex, new Rect(0.0f, 0.0f, originalTex.width, originalTex.height), new Vector2(0.5f, 0.5f), 100.0f);
        name.text = tileData.tileName;

        Button tileButton = tileCell.GetComponent<Button>();
        tileButton.onClick.AddListener(() => ShowTileInfo(tileCell, tileData));

    }

    private TileData readJson(string file)
    {
        StreamReader reader = new StreamReader(file);
        string json = reader.ReadToEnd();
        return JsonUtility.FromJson<TileData>(json);
    }

    private void ShowTileInfo(GameObject tileCell, TileData tileData)
    {
        series.text = tileData.tileName;
        description.text = "Description: " + tileData.description;
        color.text = "Color: " + tileData.color;
        style.text = "Style: " + tileData.styles;
        size.text = "Size: " + tileData.size;
        finish.text = "Finish: " + tileData.finish;
        string imagePath = Application.dataPath + "/Tiles" + "/" + tileData.tileName + "/" + tileData.tileName + "_Original.jpg";
        StartCoroutine(LoadTextures(imagePath, img));

        Button removeButton = remove.GetComponent<Button>();
        removeButton.onClick.RemoveAllListeners();
        removeButton.onClick.AddListener(() => RemoveTile(tileCell, tileData));

        tileInfo.SetActive(true);
    }

    private void RemoveTile(GameObject tileCell, TileData tileData)
    {
        remove.transform.parent.gameObject.SetActive(false);
        Destroy(tileCell);
        #if UNITY_EDITOR
            DeleteTextureFolder("Assets/" + tileData.texturesFolder);
            File.Delete("Assets/" + tileData.dataPath);
        #elif UNITY_STANDALONE_WIN
            DeleteTextureFolder("Tile_Management_Data/" + tileData.texturesFolder);
            File.Delete("Tile_Management_Data/" + tileData.dataPath);
        #endif
    }

    private void DeleteTextureFolder(string texturePath)
    {
        DirectoryInfo d = new DirectoryInfo(texturePath);

        foreach (FileInfo file in d.GetFiles())
        {
            Debug.Log(file);
            file.Delete();
        }

        Directory.Delete(texturePath);
    }

    IEnumerator LoadTextures(string imagePath, Image tileImage)
    {
        WWW www = new WWW(imagePath);
        yield return www;
        originalTex = www.texture;
        tileImage.sprite = Sprite.Create(originalTex, new Rect(0.0f, 0.0f, originalTex.width, originalTex.height), new Vector2(0.5f, 0.5f), 100.0f);

    }

}
