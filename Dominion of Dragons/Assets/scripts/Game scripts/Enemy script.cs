using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using JetBrains.Annotations;

public class Enemy_script : MonoBehaviour
{


   [Header("assigned vareables")]

     public Rigidbody player;


    public stats player_stats;

    public Movement player_movement;

    public Rigidbody enemy;

    public GameObject projectile;

    public LayerMask Map_objects;

    public UnityEngine.UI.Slider hp_bar;

    public Canvas enemy_canvas;

    public LineRenderer Line;

    public Diologe diologe_script;

    [Header("debugging/viewing vareables")]

    public bool attacking = false;

    public float cooldown = 0;

    public Vector3 distanceXYZ;
    public float distanceTOTAL;

    public bool see_player;

    public float helth_current = 100;

    public bool is_alive = true;

    [Header("a stunned creature cant move or attack")]
    public bool stunned = false;

    [Header("0=normal      0.5=half speed, attacks half as oftan     1=unable to move or attack")]
    public float Frozen = 0;



    [Header(" X: dammage taken   Y: interval between dammage (in seconds)  Z: time until next dammage instance")]
    public Vector3 dammage_over_time = new Vector3(0, 0, 0);



    [Header("You can use this to add your own custom condishions. use string \"none\" when under no speshal condishion")]
    public string[] Condishions = new string[5]{ "none", "none","none","none","none"};



    [Header("how much longer each of the custom condishions will last")]
    public float[] Condishions_durations = new float[5] {0,0,0,0,0};

    [Header("editing vareables")]
    public float helth_maximum = 100;

    public bool standing_guard;

    public float sight_distance_far;

    public float sight_distance_close;

    public float speed;


    [Header("a=archer k=knight m=mage")]
    public char type;

    
    void Start()
    {
        hp_bar.maxValue = helth_maximum;
        hp_bar.value = helth_maximum;
        enemy = gameObject.GetComponent<Rigidbody>();

        code2 = plays.GetComponent<BreathCode>();
        cooldown = 0;
        attacking = false;
        helth_current = helth_maximum;
        is_alive = true;


        see_player = false;
        Line.gameObject.SetActive(false);
    }

     IEnumerator Melle_attack()
    {
        float random = UnityEngine.Random.Range(0, 30f);
        if (random > 29)
        {
            print("HEY!");
            diologe_script.overhear("Solger", "*>Take THIS you dirty scoundrel!", 3f , enemy.position, 15);
        }

        attacking = true;
        yield return new WaitForSeconds(0.2f);

        if (distanceTOTAL <= 5)
        {
         player_stats.health -= 5;
            cooldown = 1;
        }
        else
        {
            cooldown = 0.4f;
        }
        attacking = false;
    }

    IEnumerator shoot_arrow()
    {
        attacking = true;
        yield return new WaitForSeconds(0.3f);

        GameObject arrow = Instantiate(projectile);
        arrow.SetActive(true);
        arrow.name = "arrow";
        arrow.transform.position = enemy.position;

        Rigidbody arrow_force = arrow.GetComponent<Rigidbody>();

        arrow_force.position = enemy.position;
        
        arrow_force.AddForce(distanceXYZ*(65+(UnityEngine.Random.Range(0,15)) ));

        float randomness = 3;

        if (type == 'a')
        {
            randomness = 1.5f;
        }
        arrow_force.AddForce(UnityEngine.Random.Range((-1)*randomness, randomness), 0.5f , UnityEngine.Random.Range(-3, 3));

        arrow_force.useGravity = false;
        
        if (type == 'a')
        {
            cooldown = 2.5f;

        }
        else
        {
            cooldown = 3.5f;

        }
        attacking = false;

        yield return new WaitForSeconds(0.1f);

        arrow_force.useGravity = true;


        yield return new WaitForSeconds(5f);
        if (arrow)
        {
            Destroy(arrow);

        }

    }

    IEnumerator magic_blast()
    {
        attacking = true;
        yield return new WaitForSeconds(1f);

        float count = 0;
        Line.gameObject.SetActive(true);
        float energy_drained = 0;

        while (count<=4)
        {
            Line.SetPosition(0,new Vector3(0,0,0));
            Line.SetPosition(1, distanceXYZ);

            count += Time.deltaTime;

            float angle_y = MathF.Atan((distanceXYZ.z * Mathf.Rad2Deg) / (distanceXYZ.x * Mathf.Rad2Deg));
            float angle_x = MathF.Atan((distanceXYZ.y * Mathf.Rad2Deg) / (distanceXYZ.z * Mathf.Rad2Deg));

            RaycastHit hit;

            //if (Physics.Raycast(new Ray(enemy.position, new Vector3(angle_x, angle_y, 0)), out RaycastHit hit, 500))

            if (Physics.Linecast(enemy.position,player.position, out hit))
            {
                if (hit.collider.gameObject.CompareTag("Player"))
                {
                    player_movement.energy_draining = true;
                    player_stats.stanima_breath = Mathf.Clamp(player_stats.stanima_breath - (Time.deltaTime * 3f), 0, 1000000);
                    player_movement.stanima = Mathf.Clamp( player_movement.stanima-(Time.deltaTime * 3f),0,1000000);

                    energy_drained += Time.deltaTime * 4f;

                    Line.SetPosition(1, distanceXYZ);
                    //print("HIT REAL");
                }
                else
                {
                    Line.SetPosition(1, hit.collider.gameObject.transform.position - enemy.position);
                   // print("HIT");

                }


            }
            else
            {
                Line.SetPosition(1, distanceXYZ);

            }

            yield return null;

        }

        Line.gameObject.SetActive(false);
        player_movement.energy_draining = false;

        yield return new WaitForSeconds(1f);


        GameObject arrow = Instantiate(projectile);
        arrowscript arrow_script = arrow.GetComponent<arrowscript>();
        arrow_script.damage = energy_drained;


arrow.SetActive(true);
        arrow.name = "arrow";
        arrow.transform.position = enemy.position;

        Rigidbody arrow_force = arrow.GetComponent<Rigidbody>();

        arrow_force.position = enemy.position;

        arrow_force.AddForce(distanceXYZ * (100+ (UnityEngine.Random.Range(0,30))  ));

        arrow_force.AddForce(UnityEngine.Random.Range(-0.5f, 0.5f), 0, UnityEngine.Random.Range(-3, 3));

        arrow_force.useGravity = false;

        cooldown = 8f;
        attacking = false;

        float curent_player_hp = player_stats.health;

        yield return new WaitForSeconds(1.2f);

        if (player_stats.health < curent_player_hp)
        {
           
                diologe_script.overhear("Mage", "FEEL*> the wrath of my MAGIC!", 3.5f, enemy.position, 40);
            
        }





      
    }

    // Update is called once per frame
    void Update()
    {
        //--------------------------
        //this code hanndles health
        //--------------------------
        if (helth_current != 0 && is_alive == false)
        {
            helth_current = 0;
        }
        if (helth_current > helth_maximum)
        {
            helth_current = helth_maximum;
        }
        else if (helth_current < 0)
        {
            helth_current = 0;
            is_alive = false;
        }

        enemy_canvas.transform.rotation = Camera.main.transform.rotation;
        hp_bar.value = helth_current;

        //--------------------------
        //this code hanndles Dammge over time
        //--------------------------
        if (dammage_over_time.x > 0)
        {
            if (dammage_over_time.z <= 0)
            {
                dammage_over_time.z = dammage_over_time.y;

                if (is_alive == true)
                {
                    helth_current -= dammage_over_time.x;
                }

            }
            else
            {
                dammage_over_time.z -= Time.deltaTime;

            }
        }

        //-----------------------------------
        //this code hanndles condishions durations
        //-------------------------------------
        for (int i = 0; i < Condishions.Length; i++)
        {
            if (Condishions[i] != "none")
            {
                Condishions_durations[i] -= Time.deltaTime;
                if (Condishions_durations[i] <= 0)
                {
                    Condishions[i] = "none";
                    Condishions_durations[i] = 0;
                }
            }
        }


        //-----------------------------------
        //combat and player detection code
        //-----------------------------------

        if (cooldown > 0)
        {
            
            cooldown = Mathf.Clamp(cooldown - (Time.deltaTime*(1-Frozen)), 0, 500);
        }

        //distance check

        distanceXYZ = new Vector3(player.position.x - enemy.position.x, player.position.y - enemy.position.y, player.position.z - enemy.position.z);

        distanceTOTAL = MathF.Sqrt( (distanceXYZ.x * distanceXYZ.x) + (distanceXYZ.y * distanceXYZ.y) + (distanceXYZ.z * distanceXYZ.z)  );


        //checks if enemy can see player

        if (distanceTOTAL <= sight_distance_close || (distanceTOTAL <= (sight_distance_close * 2) && player_movement.mode =='f'))
        {
            see_player = true;
        }
        else if (distanceTOTAL <= sight_distance_far || (distanceTOTAL <= (sight_distance_far * 2) && player_movement.mode =='f'))
        {

            if (Physics.Linecast(enemy.position,player.position, Map_objects) )
            {
                see_player = false;
            }
            else
            {
                see_player = true;
            }


        }
        else
        {
            see_player = false;
        }



        if (see_player == true && stunned == false && is_alive == true && player_stats.Hached == true)
        {

        //attacks start
            if (player_movement.mode == 'w')
            {

                //ground attacks start

                if (type == 'k')
                {
                    if (distanceTOTAL <= 7 && attacking==false && cooldown==0)
                    {
                        StartCoroutine(Melle_attack());
                    }
                }
                else if (type=='a')
                {
                    if ( attacking == false && cooldown == 0)
                    {
                        StartCoroutine(shoot_arrow());
                    }
                }
                else if (type == 'm')
                {
                    if (attacking == false && cooldown == 0)
                    {
                        StartCoroutine(magic_blast());

                    }

                }
                //ground attacks end

            }
            else
            {
                //air attacks start

                if (type =='k' || type == 'a')
                {
                    if (attacking == false && cooldown == 0)
                    {
                        StartCoroutine(shoot_arrow());

                    }

                }
                else if (type == 'm')
                {
                    if (attacking == false && cooldown == 0)
                    {
                        StartCoroutine(magic_blast());

                    }


                }
                //air attacks end

            }
            //attacks end


            //movement start

            float finalspeed = speed * (1 - Frozen);
            if (player_movement.mode == 'w' && standing_guard == false && stunned == false && is_alive==true && player_stats.Hached == true) 
            {
                switch (type)
                {

                    case 'k':

                        if (distanceTOTAL > 2.5f)
                        {
                          //  print("move");

                            enemy.linearVelocity = new Vector3(distanceXYZ.normalized.x * finalspeed, enemy.linearVelocity.y, distanceXYZ.normalized.z * finalspeed);
                        }
                        else
                        {
                            enemy.linearVelocity = new Vector3(0, enemy.linearVelocity.y, 0);

                        }
                        break;

                    case 'a':

                        if (distanceTOTAL < 15)
                        {
                          //  print("move");

                            enemy.linearVelocity = new Vector3(distanceXYZ.normalized.x *(finalspeed * (-0.3f)), enemy.linearVelocity.y, distanceXYZ.normalized.z * (finalspeed * (-0.3f)));
                        }
                        else
                        {

                            enemy.linearVelocity = new Vector3(0, enemy.linearVelocity.y, 0);

                        }

                        break;

                    case 'm':

                        if (distanceTOTAL < 20)
                        {
                         //  print("move");

                            enemy.linearVelocity = new Vector3(distanceXYZ.normalized.x * (finalspeed * (-0.3f)), enemy.linearVelocity.y, distanceXYZ.normalized.z * (finalspeed * (-0.3f)));
                        }
                        else
                        {

                            enemy.linearVelocity = new Vector3(0, enemy.linearVelocity.y, 0);

                        }
                        break;
                }
            }
            else
            {
                if (distanceTOTAL < 20)
                {

                    enemy.linearVelocity = new Vector3(distanceXYZ.normalized.x * (finalspeed * (-0.3f)), enemy.linearVelocity.y, distanceXYZ.normalized.z * (finalspeed * (-0.3f)));
                }
                else
                {

                    enemy.linearVelocity = new Vector3(0, enemy.linearVelocity.y, 0);

                }
            }
          
        }
    }
    [Header("dragonbreath damage stuff")]
    [Serialize] public bool candamageE = false;
    public bool Flamebreath = true;
    public bool iceBreath = false;
    public bool lightnighbreath = false;
    public float timer2 = 0f;
    public float damagetick = 0f; //when the damage tick happens/ the max timer
    private float backuptick;
    private bool setbackup = true;
    public float lightnightcharge = 1f;
    public float flamedamage = 10f;
    public float lightningdamagemin = 30f;
    public float lightningdamagemax = 100f;
    public float lighningdamage = 0.0f;
    public float lighningsurpressing = 0.0f; //the number it divides by to get the finnal number for the damage
    public float icedamage = 20f;
    public BreathCode code2;
    public breathdamage breathD;
    public GameObject breathhitbox;
    public GameObject plays;
    private void FixedUpdate()
    {

        if (candamageE == true)
        {
            timer2 += Time.deltaTime;
            if (setbackup == true) { backuptick = damagetick; }
            Flamebreath = code2.Flamebreath;
            iceBreath = code2.iceBreath;
            lightnighbreath = code2.lightnighbreath;
            if (lightnighbreath == true)
            { setbackup = false; damagetick = lightnightcharge; }
            if (lightnighbreath == false)
            {
                damagetick = backuptick;
            }
            if (timer2 >= damagetick)
            {
                timer2 = 0;
                if (lightnighbreath == true)
                {
                    lighningdamage = lightnightcharge + Time.deltaTime;
                    lighningdamage = lighningdamage * 0.7f;
                    //helth_current = helth_current - lightningdamage;
                    if(Input.GetKeyUp(KeyCode.Mouse0))
                    {
                        if (lighningdamage >= lightningdamagemax) { lighningdamage = lightningdamagemax;}
                        if (lighningdamage <= lightningdamagemin) { lighningdamage = lightningdamagemin;}
                    }
                }
                if (iceBreath == true)
                {
                    helth_current = helth_current - icedamage;
                    Frozen = 0.5f;
                }
                if (Flamebreath == true)
                {
                    helth_current = helth_current - flamedamage;
                    dammage_over_time = new(4, 2, 2);

                }
            }
            if (!breathhitbox.activeInHierarchy)
            {
                candamageE = false;
            }
        }
    }
}
