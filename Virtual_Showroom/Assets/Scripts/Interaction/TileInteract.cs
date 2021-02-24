using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileInteract : BaseInteract
{
    private bool focused;

    public override void InteractPress()
    {
        //Debug.Log("Interact Enter with " + gameObject.name);
        //gameObject.SendMessage("PClicked");
    }

    public override void InteractRelease()
    {
        //Debug.Log("Interact Exit with " + gameObject.name);
        gameObject.SendMessage("PClicked");
    }

    public override void Interact()
    {
        //Debug.Log("Interact Stay with " + gameObject.name);
        focused = true;
        this.gameObject.GetComponent<MeshRenderer>().enabled = true;
    }

    private void Update()
    {
        if (focused)
        {
            focused = false;

        } else
        {
            this.gameObject.GetComponent<MeshRenderer>().enabled = false;
        }
    }
}

