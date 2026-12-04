using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class breathdamage : MonoBehaviour
{
    public NewMonoBehaviourScript Enemyscript;
    public bool Flamebreath = true;
    public bool iceBreath = false;
    public bool lightnighbreath = false;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Flamebreath = true;
            iceBreath = false;
            lightnighbreath=false;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { lightnighbreath = true; Flamebreath = false; iceBreath = false; }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { iceBreath = true; lightnighbreath = false; Flamebreath = false; }
    }
    private void Start()
    {
        Debug.Log("Meow");
    }

    void OnTriggerEnter(Collider other)
    {
        if (CompareTag("enemy"))
        {
            Enemyscript.helth_current -= 10;
            if(lightnighbreath == true)
            {
                //stun
            }
            if (iceBreath == true)
            {
                //icethingy
            }
            if(Flamebreath == true)
            {

            }
        }
    }
}
