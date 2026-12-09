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
    public List<GameObject> targets = new List<GameObject>();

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
                if (lightnighbreath == true)
                {
                    //stun
                }
                if (iceBreath == true)
                {
                    //icethingy
                }
                if (Flamebreath == true)
                {
                    //work in progress
                    //targets.GetComponent<NewMonoBehaviourScript>().raypos = hitpoint;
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
