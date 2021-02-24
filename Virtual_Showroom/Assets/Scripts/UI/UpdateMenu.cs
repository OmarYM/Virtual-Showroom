using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpdateMenu : MonoBehaviour
{
    // Start is called before the first frame update

    public RectTransform _element;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      


    }
}
/*

private void Start()
{
    StartPosY = content.GetComponentInParent<RectTransform>().rect.position.y;
    cellWidth = content.GetComponent<GridLayoutGroup>().cellSize.x;
    cellHeight = content.GetComponentInParent<GridLayoutGroup>().cellSize.y + content.GetComponent<GridLayoutGroup>().spacing.y;
    windowWidth = content.GetComponentInParent<RectTransform>().rect.width;
}


private void Update()
{
    Transform[] allChildren = content.GetComponentsInChildren<Transform>();

    float posY = content.GetComponent<RectTransform>().rect.position.y - StartPosY;

    int buttonsPerRow = (int)(windowWidth / cellWidth);
    int currentRow = (int)(posY / cellHeight);


    Debug.Log(cellHeight + " " + posY + " " + buttonsPerRow + " " + currentRow + " ");

    for (int i = 0; i < allChildren.Length; i++)
    {
        Transform child = allChildren[i];

        if (child != this.gameObject.transform)
        {
            if (i / buttonsPerRow < currentRow)

                child.gameObject.SetActive(false);
            else
            {
                child.gameObject.SetActive(false);
            }
        }



    }

}
}
*/