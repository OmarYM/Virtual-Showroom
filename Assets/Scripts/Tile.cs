using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tile", menuName = "Tile")]
public class Tile : ScriptableObject {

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
    public string materialPath;
    public string cardPath;
}