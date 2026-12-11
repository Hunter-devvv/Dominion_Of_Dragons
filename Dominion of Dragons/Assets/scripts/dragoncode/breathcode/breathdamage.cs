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
    BreathCode code2;
    public GameObject player2;
    public List<GameObject> targets = new List<GameObject>();
    // public List<NewMonoBehaviourScript> testcode = new List<NewMonoBehaviourScript>();
    private float timer2 = 0f;
    private float timerlimit2 = 0f;

    void Update()
    {
        //timer2 = code2.timer;
        if (Input.GetKeyDown(KeyCode.Alpha1))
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
        player2 = GameObject.Find("player");
        code2 = player2.GetComponent<BreathCode>();
        // timerlimit2 = code2.timerlimit;
    }
    void OnTriggerEnter(Collider other)
    {
        if (!this.targets.Contains(other.gameObject))
        {
            //this.targets.Add(other.obj);
            other.TryGetComponent<NewMonoBehaviourScript>(out Enemyscript);
        }
        if(other.TryGetComponent<NewMonoBehaviourScript>(out var targets))
        {
            Debug.Log("Meow");
            //testing
        }
        //foreach (GameObject obj in code2)
        //{
        //    if (obj != null)
        //    {
        //        if (timer2 == timerlimit2)
        //        {
        //            if (lightnighbreath == true)
        //            {
        //                //stun (?)
        //            }
        //            if (iceBreath == true)
        //            {
        //                //icethingy (?)
        //            }
        //            if (Flamebreath == true)
        //            {
        //                Enemyscript.helth_current = -10f;
        //                Enemyscript.dammage_over_time = new(4, 2, 2);
        //            }
        //        }
        //    }
        //}
    }

    private void OnTriggerExit(Collider other)
    {
        if (targets.Contains(other.gameObject))
        {
            targets.Remove(other.gameObject);
        }
    }
}
