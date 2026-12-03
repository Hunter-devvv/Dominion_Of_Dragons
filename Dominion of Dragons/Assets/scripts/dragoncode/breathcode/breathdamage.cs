using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class breathdamage : MonoBehaviour
{
    
    public ParticleSystem ps;
    public NewMonoBehaviourScript Enemyscript;

    private void Start()
    {
        Debug.Log("Meow");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CompareTag("enemy"))
        {
            Enemyscript.helth_current -= 10;
            Debug.Log("Hit");
        }
    }
}
