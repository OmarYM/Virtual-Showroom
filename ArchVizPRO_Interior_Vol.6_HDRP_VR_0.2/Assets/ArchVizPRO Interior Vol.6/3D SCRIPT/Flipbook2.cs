using UnityEngine;
using System.Collections;

class Flipbook2 : MonoBehaviour
{
    [SerializeField] public int columns = 8;
    [SerializeField] public int rows = 8;
    [SerializeField] public float framesPerSecond = 10f;
    [SerializeField] private Material _Rain;

    //the current frame to display
    private int index = 0;

    void Start()
    {
        StartCoroutine(updateTiling());

        //set the tile size of the texture (in UV units), based on the rows and columns
        Vector2 size = new Vector2(1f / columns, 1f / rows);
        _Rain.SetTextureScale("_BaseColorMap", size);
    }

    private IEnumerator updateTiling()
    {
        while (true)
        {
            //move to the next index
            index++;
            if (index >= rows * columns)
                index = 0;

            //split into x and y indexes
            Vector2 offset = new Vector2((float)index / columns - (index / columns), //x index
                                          (index / columns) / (float)rows);          //y index

            _Rain.SetTextureOffset("_BaseColorMap", offset);

            yield return new WaitForSeconds(1f / framesPerSecond);
        }

    }
}
