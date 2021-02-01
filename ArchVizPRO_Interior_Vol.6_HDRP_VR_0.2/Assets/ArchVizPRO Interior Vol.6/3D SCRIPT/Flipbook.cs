using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flipbook : MonoBehaviour {

    [SerializeField] private Material _RainFlipbook;
    [SerializeField] private float _Velocity;
    [SerializeField] private float Speed;
    [SerializeField] private float Multiply;

    private void Start()
    {
        StartCoroutine(VelocityIncrease());
    }

    private void Update()
    {
        /*
        Speed ++ ;
        //Speed += Time.deltaTime;
        */
        _RainFlipbook.SetFloat("_Velocity", Speed);
    }

    public IEnumerator VelocityIncrease ()
    {
        while (true) {

            Speed++;
            yield return new WaitForSeconds(0.5f);
            //Speed++;
        }
    }

}
