using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMaterial : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Pclicked()
    {
        if(SceneHandler.selectedTile != null)
            this.GetComponent<MeshRenderer>().material = SceneHandler.selectedTile;
            Tutorial.tileChanged = true;

    }
}
