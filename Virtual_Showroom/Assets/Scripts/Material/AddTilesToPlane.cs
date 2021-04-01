using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddTilesToPlane : MonoBehaviour
{

    //private bool hasTiles = false;
    public GameObject tile;
    //public Material UnderMaterial;
    public float spacer;


    // Start is called before the first frame update
    void newTile()
    {
        this.gameObject.SetActive(true);
        float tileX = (float)0.05;
        float tileY = (float)0.05;
        //Debug.Log(tileX);
        if (SceneHandler.tileSize.x != 0 || SceneHandler.tileSize.y != 0)
        {

            tileX = SceneHandler.tileSize.x/1000;
            tileY = SceneHandler.tileSize.y/1000;

            Debug.Log(tileX);

        }

        float rot = tileX == tileY ? 90 : 180;


        float width = this.transform.localScale.x;
        float length = this.transform.localScale.z;


        int tw = (int)System.Math.Floor(width / (tileX + spacer));
        int tl = (int)System.Math.Floor(length / (tileY + spacer));


        double remainderX = ((width / (spacer + tileX)) % 1) * (spacer + tileX);
        double remainderY = ((length / (spacer + tileY)) % 1) * (spacer + tileY);

        //Debug.Log(width + "-" + tileX+ " " + tileY + " " + tw * tileX + " " + tw * tileY);

        /*if (this.transform.parent != null)
        {
            tile.transform.parent = this.transform.parent;
        }*/



        
        //this.GetComponent<MeshRenderer>().material = UnderMaterial;
        tile.SetActive(false);
        tile.GetComponent<MeshCollider>().enabled = false;


        // Deals with remainder if tiles dont perfectly fit plane in X direction

        if ((width / (spacer + tileX)) % 1 > 0)
        {
            tile.transform.localScale = new Vector3((float)remainderX, (float)0.001, tileY);
            for (int i = 0; i < tl; i++)
            {

                GameObject newTile = Instantiate(tile, this.transform.localPosition, this.transform.rotation);

                int r = Random.Range(0, 3);
                newTile.transform.Rotate(new Vector3(0, r * 180, 0));   //random rotation by n*180 degrees

                newTile.transform.SetParent(this.transform);
                newTile.transform.localPosition = new Vector3((float)(10 * (-tw * (tileX + spacer) / 2) / width), (float)-0.001, (float)(10 * (i * (tileY + spacer) - tl * (tileY + spacer) / 2 + (tileY + spacer) / 2 + remainderY / 2) / length));
            }
        }


        // Fills plane with tiles

        for (int i = 0; i < tw; i++)
        {
            for (int j = 0; j < tl; j++)
            {
                tile.transform.localScale = new Vector3(tileX, (float)0.001, tileY);

                GameObject newTile = Instantiate(tile, this.transform.localPosition, this.transform.rotation);
                //Debug.Log(width + "-" + tileX*i + " " + tileY*j + " " + tw*tileX + " " + tw*tileY);

                int r = Random.Range(0, 3);
                newTile.transform.Rotate(new Vector3(0, r * rot, 0));   //random rotation by n*90 degrees or n*180 degrees

                newTile.transform.SetParent(this.transform);
                newTile.transform.localPosition = new Vector3((float)(10 * (i * (tileX + spacer) - tw * (tileX + spacer) / 2 + (tileX + spacer) / 2 + remainderX / 2) / width), (float)-0.001, (float)(10 * (j * (tileY + spacer) - tl * (tileY + spacer) / 2 + (tileY + spacer) / 2 + remainderY / 2) / length));

            }
        }


        //Deals with missing piece if both sides dont fit tiles

        if (((length / (spacer + tileY)) % 1 > 0) && ((width / (spacer + tileX)) % 1 > 0))
        {
            tile.transform.localScale = new Vector3((float)remainderX, (float)0.001, (float)remainderY);

            GameObject newTile = Instantiate(tile, this.transform.localPosition, this.transform.rotation);

            int r = Random.Range(0, 3);
            newTile.transform.Rotate(new Vector3(0, r * 180, 0));   //random rotation by n*90 degrees or n*180 degrees or n*180 degrees

            newTile.transform.SetParent(this.transform);
            newTile.transform.localPosition = new Vector3((float)(10 * (-tw * (tileX + spacer) / 2) / width), (float)-0.001, (float)(10 * (-tl * (tileY + spacer) / 2) / length));

        }

        // Deals with remainder if tiles dont perfectly fit plane in Y direction

        if ((length / (spacer + tileY)) % 1 > 0)
        {
            tile.transform.localScale = new Vector3(tileX, (float)0.001, (float)remainderY);
            for (int i = 0; i < tw; i++)
            {

                GameObject newTile = Instantiate(tile, this.transform.localPosition, this.transform.rotation);

                int r = Random.Range(0, 3);
                newTile.transform.Rotate(new Vector3(0, r * 180, 0));   //random rotation by n*90 degrees or n*180 degrees

                newTile.transform.SetParent(this.transform);
                newTile.transform.localPosition = new Vector3((float)(10 * (i * (tileX + spacer) - tw * (tileX + spacer) / 2 + (tileX + spacer) / 2 + remainderX / 2) / width), (float)-0.001, (float)(10 * (-tl * (tileY + spacer) / 2) / length));
            }
        }


    }





    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator ChangeTiles()
    {

        this.GetComponent<MeshRenderer>().enabled = true;
        Transform[] allChildren = GetComponentsInChildren<Transform>(true);

        
        Material tmat = SceneHandler.selectedTile;

        GameObject g = new GameObject();

        if (allChildren.Length > 2)
        {

            if (SceneHandler.selectedTile != allChildren[2].gameObject.GetComponent<MeshRenderer>().material)
            {
                for (int i = allChildren.Length-1; i > 1 ; i--)
                {
                    Debug.Log(i);
                    Transform child = allChildren[i];

                    child.SetParent(g.transform);
                    

                }

                Destroy(g);

               Debug.Log(GetComponentsInChildren<Transform>(true));


                newTile();

                allChildren = GetComponentsInChildren<Transform>(true);

                

                for (int i = 2; i < allChildren.Length; i++)
                {

                    Transform child = allChildren[i];
                    //Debug.Log(tmat);
                    child.gameObject.GetComponent<MeshRenderer>().material = tmat;
                    child.gameObject.SetActive(true);
                    yield return new WaitForSeconds(0.00001F);

                }


                allChildren[1].gameObject.GetComponent<MeshRenderer>().enabled = true;
            }

        } else {

            newTile();

            allChildren = GetComponentsInChildren<Transform>(true);


            for (int i = 2; i < allChildren.Length; i++)
            {

                Transform child = allChildren[i];
                //Debug.Log(tmat);
                child.gameObject.GetComponent<MeshRenderer>().material = tmat;
                child.gameObject.SetActive(true);
                yield return new WaitForSeconds(0.00001F);

            }

            allChildren[1].gameObject.GetComponent<MeshRenderer>().enabled = true;
        }

    }


    
    public void PClicked()
    {

        StartCoroutine("ChangeTiles");

    }
}
