using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectInteract : BaseInteract
{

    public override void InteractPress()
    {
        Debug.Log("Interact Enter with " + gameObject.name);
    }

    public override void InteractRelease()
    {
        Debug.Log("Interact Exit with " + gameObject.name);
    }

    public override void Interact()
    {
        Debug.Log("Interact Stay with " + gameObject.name);
    }
}

