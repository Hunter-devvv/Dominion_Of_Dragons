using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine.InputSystem.Controls;

public class stats : MonoBehaviour
{
    public float health_max=100;
    public float health=100;

    public int skill_points = 0;

    public Movement player_movement;

    public float stanima_breath = 100;
    public float stanima_breath_max = 100;

    public int fire_breath_level=0;
    public int ice_breath_level = 0;

    public int lightning_breath_level = 0;

    public bool Hached =false;

    public GameObject data_object;
    public Data_save data_script;

    public bool dead = false;

    public float stanima_rechargeing=0;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hached = false;
        Time.timeScale = 1f;
        stanima_rechargeing = 0;
        dead = false;
        StartCoroutine(LOOK());
        skill_points = 0;
        fire_breath_level = 1;
        ice_breath_level = 0;
        lightning_breath_level = 0;
        health = health_max;
        stanima_breath = stanima_breath_max;
     

    }

    IEnumerator LOOK()
    {
        for (int i = 0; i < 10; i++)
        {
            yield return null;
            data_object = GameObject.Find("Data Save");

            if (data_object)
            {
                data_script = data_object.GetComponent<Data_save>();
                if (data_script)
                {
                    if (data_script.dificulty == 0)
                    {
                        health_max = health_max * 1.2f;
                        stanima_breath_max *= 1.2f;

                    }
                    else if (data_script.dificulty == 2)
                    {
                        health_max = health_max * 0.8f;
                        stanima_breath_max *= 0.8f;
                    }
                    health = health_max;
                    stanima_breath = stanima_breath_max;
                    i = 20;
                }
            }


        }


    }
    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            dead = true;
            Time.timeScale = 0.25f;
        }
        if (health < health_max)
        {
            health = Mathf.Clamp(health + ((Time.deltaTime * 1.2f) * (health_max / 100)), 0, health_max);
        }
        if (stanima_breath < stanima_breath_max && player_movement.energy_draining==false )
        {
            if (stanima_rechargeing > 0)
            {
                stanima_rechargeing = Mathf.Clamp(stanima_rechargeing - Time.deltaTime , 0,9999);

            }
            else
            {
                stanima_breath = Mathf.Clamp(stanima_breath + (Time.deltaTime * 15), 0, stanima_breath_max);

            }
        }
    }
}
