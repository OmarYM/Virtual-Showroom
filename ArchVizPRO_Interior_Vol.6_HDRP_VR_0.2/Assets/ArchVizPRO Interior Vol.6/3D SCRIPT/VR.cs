using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VR : MonoBehaviour
{
    public float RenderScale = 1;

    void Start()
    {
        UnityEngine.XR.XRSettings.eyeTextureResolutionScale = RenderScale;

       // QualitySettings.antiAliasing = 2;
    }
}
