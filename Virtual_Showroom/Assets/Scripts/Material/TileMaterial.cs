using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileMaterial
{
    public Material[] mats;
    public string name;
    public int x;
    public int y;
    

   public Material getMaterial()
    {
        if(mats.Length > 0)
        {
            return mats[(int)Random.Range(0, mats.Length - 1)];
        }

        return GameObject.FindObjectOfType<Material>();
    }
}
