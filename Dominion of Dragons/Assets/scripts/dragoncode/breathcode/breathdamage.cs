using Mono.Cecil.Cil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class breathdamage : MonoBehaviour
{
    public NewMonoBehaviourScript Enemyscript;
    public bool Flamebreath = true;
    public bool iceBreath = false;
    public bool lightnighbreath = false;
    public bool candamage = false;
    BreathCode code2;
    public GameObject player2;


    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    Flamebreath = true;
        //    iceBreath = false;
        //    lightnighbreath=false;
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha2)) { lightnighbreath = true; Flamebreath = false; iceBreath = false; }
        //if (Input.GetKeyDown(KeyCode.Alpha3)) { iceBreath = true; lightnighbreath = false; Flamebreath = false; }
    }
    private void Start()
    {
        player2 = GameObject.Find("playertemp");
        code2 = player2.GetComponent<BreathCode>();
    }
    GameObject obj;
    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("enemy"))
        {
            obj = other.gameObject;
            Debug.Log("Meow");
            candamage = true;
            obj.GetComponent<NewMonoBehaviourScript>().candamageE = candamage;
        }
        if (obj == null)
        { return;}
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("enemy"))
        {
            obj = other.gameObject;
            Debug.Log("Meow");
            candamage = true;
            obj.GetComponent<NewMonoBehaviourScript>().candamageE = candamage;
        }
    }
}
