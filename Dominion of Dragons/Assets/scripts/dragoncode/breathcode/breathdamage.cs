using Mono.Cecil.Cil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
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
    private float timer2 = 0f;
    private float timerlimit2 = 0f;

    void Update()
    {
        timer2 = code2.timer;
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
        player2 = GameObject.Find("playertemp");
        code2 = player2.GetComponent<BreathCode>();
        timerlimit2 = code2.timerlimit;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!targets.Contains(other.gameObject))
        {
            targets.Add(other.gameObject);
        }
        foreach (GameObject obj in targets)
        {
            if (obj != null && obj.TryGetComponent<NewMonoBehaviourScript>(out Enemyscript))
            {
                if (timer2 == timerlimit2)
                {
                    if (lightnighbreath == true)
                    {
                        //stun (?)
                    }
                    if (iceBreath == true)
                    {
                        //icethingy (?)
                    }
                    if (Flamebreath == true)
                    {
                        Enemyscript.helth_current = -10f;
                        Enemyscript.dammage_over_time = new(4, 2, 2);
                    }
                }
            }

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (targets.Contains(other.gameObject))
        {
            targets.Remove(other.gameObject);
        }
    }
}
