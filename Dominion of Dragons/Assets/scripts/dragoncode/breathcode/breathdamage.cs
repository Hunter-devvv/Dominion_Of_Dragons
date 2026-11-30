using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class breathdamage : MonoBehaviour
{
    public ParticleSystem ps;
    //private helth_current helth_current;
    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("humans"))
        {

        }
    }
}
