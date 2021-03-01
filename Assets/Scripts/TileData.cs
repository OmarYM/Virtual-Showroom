using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TileData{
    public string tileName;
    [TextArea(15,20)]
    public string description;

    // Size of the tiles
    public string size;
    // public int height;
    // public int width;
    public string color;
    public string styles;
    public string finish;
    public string texturesFolder;
    public string dataPath;
}