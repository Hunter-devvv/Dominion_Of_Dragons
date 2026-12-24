
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

using System.Reflection;
using System.Collections;
using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine.InputSystem.Controls;


public class Movement : MonoBehaviour
{
    [Header("asighned objects/components vareables")]

    public Rigidbody player;
    public ConstantForce Force;
    public Transform point;
    public Transform fakepoint;

    public Transform move_l;

    public Transform move_r;


    public Transform move_l_f;

    public Transform move_r_f;



    public GameObject Model;

    public Transform dragon;

    public player_collide player_hitbox;

    public stats player_stats;

    public PlayerInput controler_input;
    public CONTROLLER input2;

    public LayerMask floor;

    [Header("debuging vareables")]


    //this is so when a player switches to glide mode, they dont start regaining stainma for the 1.5 seconds;
    public float just_switched = 0;

    public float camera_correct = 0;
    public float momentumDown;

    public float momentumforward;

    public float TOTALMOMENTUM;

    public float up_boost;

    public float tilt = 0;
    public float fly_time = 0;

   //To change how total fly time is calulated, find and replace the following line of code (its always the same)
    //fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

    public float fly_time_bace = 0;

    public bool fast_fly = false;
    public float fly_l_r_present = 0;

    public float boost = 0;

    public float dragon_rotation;

    public float canfly = 0;


    public char mode = 'w';
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    public int forward = 0;
    public int side = 0;

    public float falling = 0;

    public bool fastbackwards = false;

    public bool energy_draining = false;

    public int netted = 0;

    public GameObject data_object;
    public Data_save data_script;


    [Header("editable vareables")]

    public float max_fast_fly = 7;
    public float fly_aceleration_modifier;
    public float fly_decleration_modifier;

    public float walkspeed;

    public float dragon_walk_rotate_multiplier = 1;
    public float sprint_multiplier;
    public float fast_fly_forward_turn_speed_multiplier;
    public float fast_fly_forward_turn_forward_multiplier;

    public float Left_right_fly_momentum_change_speed_multipler;

    public float fly_slow_down_multiplyer;




    public float tilt_speed_multiplyer;

    public float fly_speed_mutliplier;

    private float jump_cooldown=0;
    
    [Header("stanima vareables")]

    
    public float stanima = 100;
    public float MAX_stanima = 100;
    public float slow_down_threashhold = 0.25f;

    public float STANIMA_stand_multiplier = 1;

    public float STANIMA_walk_multiplier=1;

    public float STANIMA_sprint_multiplier=1;

    public float STANIMA_fast_fly_multiplier=1;

    public float STANIMA_slow_fly_multiplier=1;


    public float STANIMA_stand_fly_multiplier = 1;

    public float STANIMA_glide_multiplier = -0.5f;

    public int tired = 0;

    // Update is called once per frame

    private void Awake()
    {
        input2 = new CONTROLLER();
        input2.Player.Enable();
    }
    void Start()
    {
        jump_cooldown = 0;
        StartCoroutine(LOOK());

        energy_draining = false;
        falling = 0;
        canfly = 0;
        camera_correct = 0;
        tilt = 0;
        mode = 'w';
        momentumDown = 0.5f;
        momentumforward = 0.5f;
        TOTALMOMENTUM = 5;
        fast_fly = false;
        boost = 0;
        dragon_rotation = 0;
        tired = 0;
        data_object = GameObject.Find("Data Save");
        data_script = data_object.GetComponent<Data_save>();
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
                    i = 20;
                }
            }


        }


    }

    void Update()
    {
       
        if (player_stats.Hached == false)
        {
            player.useGravity = false;
            player.linearVelocity = new(0, 0, 0);
        }
        if (data_script)
        {
            if (data_script.dificulty == 2 && tired > 0 && mode == 'f')
            {
                player_stats.health -= (Time.deltaTime * 1.5f);
            }
        }
       

        if (tired == 2)
        {
            tired = 2;

            if (stanima >= MAX_stanima)
            {
                tired = 0;
            }
        }
        else
        {
            if (stanima <= 1)
            {
                mode = 'w';
                tired = 2;
            }
            else if (stanima <= (MAX_stanima * slow_down_threashhold))
            {
                tired = 1;
            }
            else
            {
                tired = 0;
            }
        }



        forward = 0;
        side = 0;
        if (player_stats.dead == false && player_stats.Hached == true)
        {
            if (Input.GetKey(KeyCode.W) || input2.Player.Move.ReadValue<Vector2>().y >= 0.3f)   //gets keybinds
            {
                forward++;

            }
            if (Input.GetKey(KeyCode.A) || input2.Player.Move.ReadValue<Vector2>().x <= -0.3f)
            {

                side--;
            }
            if (Input.GetKey(KeyCode.S) || input2.Player.Move.ReadValue<Vector2>().y <= -0.3f)
            {
                forward--;
            }
            if (Input.GetKey(KeyCode.D) || input2.Player.Move.ReadValue<Vector2>().x >= 0.3f)
            {
                side++;

            }
        }
       

        if (forward != (-1))
        {
            fastbackwards = false;
        }

        Vector3 velocetyXZY = new Vector3((player.position.x - Camera.main.transform.position.x), (player.position.y - Camera.main.transform.position.y), (player.position.z - Camera.main.transform.position.z)).normalized * 7;
        Vector3 velocetyLEFT = new Vector3((player.position.x - move_l.position.x), (player.position.y - move_l.position.y), (player.position.z - move_l.position.z)).normalized * 7;
        Vector3 velocetyRIGHT = new Vector3((player.position.x - move_r.position.x), (player.position.y - move_r.position.y), (player.position.z - move_r.position.z)).normalized * 7;
        Vector3 velocetyLEFT_FORWARD = new Vector3((player.position.x - move_l_f.position.x), (player.position.y - move_l_f.position.y), (player.position.z - move_l_f.position.z)).normalized * 7;
        Vector3 velocetyRIGHT_FOREARD = new Vector3((player.position.x - move_r_f.position.x), (player.position.y - move_r_f.position.y), (player.position.z - move_r_f.position.z)).normalized * 7;




        stanima = Mathf.Clamp(stanima, 0, MAX_stanima);

        

        player.rotation = quaternion.Euler(0, 0, 0);
        if (input2.Player.flyunfly.triggered==true && player_stats.dead==false && player_stats.Hached==true )
        {

            
            switch (mode)
            {
                case 'w':

                    if (canfly <= 0 && stanima>5 && tired<2)
                    {

                        mode = 'f';

                        if (player_hitbox.collideing >= 1)
                        {
                            up_boost = 35;

                        }

                    }
              

                    break;

                case 'f' or 'g':
                    mode = 'w';
                    break;
     

            }


        }
        if ( input2.Player.glideunglide.triggered == true)
        {

            switch (mode)
            {
                case 'w':
                  

                    break;
                case 'f':



                    if (canfly <= 0)
                    {

                        mode = 'g';
                        just_switched = 0.8f;

                        if (TOTALMOMENTUM < player.linearVelocity.magnitude)
                        {
                            TOTALMOMENTUM = player.linearVelocity.magnitude;
                        }

                    
                    }

                    break;
                case 'g':
                    

                    if (canfly <= 0)
                    {

                        mode = 'f';
                    }
                    

                    break;

            }
        }


        if ( input2.Player.speed_up.triggered == true && mode=='w' && falling>0.5f)
        {

        

                        mode = 'g';
                        just_switched = 0.8f;
            if (TOTALMOMENTUM < player.linearVelocity.magnitude)
            {
                TOTALMOMENTUM = player.linearVelocity.magnitude;
            }

        }

        if (player_stats.dead == false && player_stats.Hached == true)
        {
            switch (mode)
            {

                case 'w':

                    fly_time_bace = 0;
                    fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));
                    fast_fly = false;



                    if ((player_hitbox.collideing == 0 && player.linearVelocity.y < -1f) || (player.linearVelocity.y < -10 && player_hitbox.collideing_old == player_hitbox.collideing))
                    {

                        falling += Time.deltaTime;
                    }
                    else
                    {
                        if (falling > 3f)
                        {
                            if (data_script)
                            {
                                if (data_script.dificulty != 0)
                                {
                                    player_stats.health -= (falling * 3);

                                }
                            }
                            else
                            {
                                player_stats.health -= (falling * 3);

                            }

                            falling = 0;

                        }
                        else
                        {
                            falling = 0;
                        }


                    }
                    tilt = 0;

                    player.useGravity = true;
                    Force.enabled = false;



                    float disired_rotation_y = fakepoint.rotation.eulerAngles.y;
                    float d_rot_y = dragon.rotation.eulerAngles.y;

                    dragon_rotation = d_rot_y;

                    if (forward != 0 && side == 0)
                    {

                        //rotation
                        if (d_rot_y == disired_rotation_y)
                        {
                            dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                        }
                        else
                        {

                            float dif = disired_rotation_y - d_rot_y;

                            if (dif > 180 || dif < (-180))
                            {
                                dif = d_rot_y - disired_rotation_y;
                            }

                            if (dif > 0)
                            {

                                float change = (500 * Time.deltaTime) * dragon_walk_rotate_multiplier;
                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }


                            }
                            else
                            {
                                float change = ((-500) * Time.deltaTime) * dragon_walk_rotate_multiplier;

                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }
                            }
                        }


                        //movement

                        if ((input2.Player.sprint.IsInProgress()) && tired == 0)
                        {
                            player.linearVelocity = new Vector3(velocetyXZY.x * (((0.5f * forward) * walkspeed) * sprint_multiplier), player.linearVelocity.y, velocetyXZY.z * (((0.5f * forward) * walkspeed) * sprint_multiplier));


                            if (player_hitbox.collideing > 0 && falling == 0)
                            {
                                stanima -= Time.deltaTime * STANIMA_sprint_multiplier;

                            }






                        }
                        else
                        {
                            player.linearVelocity = new Vector3(velocetyXZY.x * ((0.5f * forward) * walkspeed), player.linearVelocity.y, velocetyXZY.z * ((0.5f * forward) * walkspeed));

                            if (player_hitbox.collideing > 0 && falling == 0 && energy_draining == false)
                            {
                                stanima -= (Time.deltaTime * STANIMA_walk_multiplier*(1/((netted*1)+1)) );

                            }



                        }





                    }
                    else if (forward == 0 && side != 0)
                    {

                        //rotation

                        float disired_rotation_y2 = disired_rotation_y + (90 * side);
                        if (d_rot_y == disired_rotation_y2)
                        {
                            dragon.rotation = Quaternion.Euler(0, disired_rotation_y2, 0);

                        }
                        else
                        {
                            float dif = disired_rotation_y - d_rot_y;

                            if (dif > 180 || dif < (-180))
                            {
                                dif = d_rot_y - disired_rotation_y;
                            }

                            if (dif > 0)
                            {

                                float change = (500 * Time.deltaTime) * dragon_walk_rotate_multiplier;
                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }


                            }
                            else
                            {
                                float change = ((-500) * Time.deltaTime) * dragon_walk_rotate_multiplier;

                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }
                            }

                        }

                        //movement


                        if (side == 1)
                        {

                            player.linearVelocity = new Vector3((velocetyRIGHT.x * 0.3f) * walkspeed, player.linearVelocity.y, (velocetyRIGHT.z * 0.3f) * walkspeed);

                            if (player_hitbox.collideing > 0 && falling == 0 && energy_draining == false)
                            {
                                stanima -= Time.deltaTime * STANIMA_walk_multiplier * (1 / ((netted * 1) + 1));

                            }



                        }
                        else
                        {
                            player.linearVelocity = new Vector3((velocetyLEFT.x * 0.3f) * walkspeed, player.linearVelocity.y, (velocetyLEFT.z * 0.3f) * walkspeed);

                            if (player_hitbox.collideing > 0 && falling == 0 && energy_draining == false)
                            {
                                stanima -= Time.deltaTime * STANIMA_walk_multiplier * (1 / ((netted * 1) + 1));

                            }


                        }


                    }
                    else if (forward != 0 && side != 0)
                    {
                        if (forward == 1)
                        {
                            camera_correct = ((side * -2000) * Time.deltaTime);
                        }

                        //rotation
                        if (d_rot_y == disired_rotation_y)
                        {
                            dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                        }
                        else
                        {

                            float dif = disired_rotation_y - d_rot_y;

                            if (dif > 180 || dif < (-180))
                            {
                                dif = d_rot_y - disired_rotation_y;
                            }

                            if (dif > 0)
                            {

                                float change = (500 * Time.deltaTime) * dragon_walk_rotate_multiplier;
                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }


                            }
                            else
                            {
                                float change = ((-500) * Time.deltaTime) * dragon_walk_rotate_multiplier;

                                if (Mathf.Abs(change) > Mathf.Abs(dif))
                                {
                                    dragon.rotation = Quaternion.Euler(0, disired_rotation_y, 0);

                                }
                                else
                                {
                                    dragon.Rotate(0, change, 0);

                                }
                            }

                        }


                        //movement


                        if (input2.Player.sprint.IsInProgress() && tired == 0)
                        {

                            player.linearVelocity = new Vector3(velocetyXZY.x * (((0.5f * forward) * walkspeed) * sprint_multiplier), player.linearVelocity.y, velocetyXZY.z * (((0.5f * forward) * walkspeed) * sprint_multiplier));

                            if (player_hitbox.collideing > 0 && falling == 0)
                            {
                                stanima -= Time.deltaTime * STANIMA_sprint_multiplier;

                            }


                        }
                        else
                        {
                            player.linearVelocity = new Vector3(velocetyXZY.x * ((0.5f * forward) * walkspeed), player.linearVelocity.y, velocetyXZY.z * ((0.5f * forward) * walkspeed));

                            if (player_hitbox.collideing > 0 && falling == 0 && energy_draining == false)
                            {
                                stanima -= Time.deltaTime * STANIMA_walk_multiplier * (1 / ((netted * 1) + 1));

                            }

                        }


                    }
                    else
                    {


                        if (player_hitbox.collideing > 0 && falling == 0 && energy_draining == false)
                        {
                            stanima -= (Time.deltaTime) * STANIMA_stand_multiplier * (1 / ((netted * 1) + 1));

                        }




                    }

                    if (jump_cooldown > 0)
                    {

                        jump_cooldown -= Time.deltaTime;
                    }
                    
                    if (input2.Player.jump.triggered == true && jump_cooldown<=0)
                    {
                        print(1);
                        Ray down_ray = new Ray(player.position, Vector3.down);

                        if (Physics.Raycast(down_ray, out RaycastHit hit, (player.gameObject.transform.lossyScale.y/2)+0.35f , floor))
                        {
                            jump_cooldown = 0.5f;
                            print(2);

                            player.AddForce(0, 800, 0);

                        }
                    }





                        break;
                    
                case 'f': //what to do on each frame while flying
                    falling = 0;

                    camera_correct = 0;
                    //dragon rotation
                    dragon.rotation = Quaternion.Euler((fakepoint.rotation.eulerAngles.x) - 5, fakepoint.rotation.eulerAngles.y, tilt);


                    player.useGravity = false;
                    Force.enabled = false;



                    if (side == 0)
                    {

                        fly_l_r_present = Mathf.Clamp(fly_l_r_present * 0.98f, -1, 1);
                        tilt = Mathf.Clamp((tilt * (0.98f)), -60, 60);

                        if (Mathf.Abs(fly_l_r_present) < 0.1f)
                        {
                            fly_l_r_present = 0;
                        }
                        if (Mathf.Abs(tilt) < 0.1f)
                        {
                            tilt = 0;
                        }

                    }

                    //sets presentage up vareable(how far up the camera is faceing)
                    float presentageUP2 = 0;




                    if (point.rotation.eulerAngles.x > 9 && point.rotation.eulerAngles.x < 90)
                    {
                        presentageUP2 = (Mathf.Clamp(((point.localRotation.eulerAngles.x) - 10), 0, 90) / 90);

                    }
                    else
                    {
                        if (point.localRotation.eulerAngles.x > 91)
                        {
                            presentageUP2 = (((point.localRotation.eulerAngles.x) - 190) / 90);

                        }
                        else
                        {
                            presentageUP2 = (((point.localRotation.eulerAngles.x) - 10) / 90);

                        }
                    }

                    if (up_boost > 0)
                    {
                        player.linearVelocity = new Vector3(0, up_boost, 0);

                        if (up_boost < 0.3f)
                        {
                            up_boost = 0;

                        }
                        else
                        {
                            up_boost = Mathf.Clamp(up_boost - (Time.deltaTime * 30), 0, 999);
                        }
                    }
                    else
                    {
                        if (forward != 0 || side != 0)
                        {
                            if (forward < 0)
                            {
                                //fly backwards code

                                if (fast_fly == false && fastbackwards == false)
                                {
                                    tilt = 0;

                                    if (side == (-1))
                                    {
                                        //fly backwards and left code

                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present - (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);
                                    }
                                    else if (side == 1)
                                    {
                                        //fly backwards and right code

                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present + (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);

                                    }
                                    else
                                    {

                                        fly_l_r_present = 0;
                                    }

                                    if (presentageUP2 < 0)
                                    {
                                        stanima -= (0.5f * Time.deltaTime);

                                    }
                                    else
                                    {
                                        stanima -= (0.5f + presentageUP2) * Time.deltaTime;

                                    }

                                    if (fly_time_bace > 0)
                                    {
                                        fly_time_bace = 0;
                                    }

                                    fly_time_bace = Mathf.Clamp(fly_time_bace - (Time.deltaTime * (5 * fly_aceleration_modifier)), -1.8f, 2f);


                                    fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));



                                    if (fly_l_r_present > 0)
                                    {
                                        //player.linearVelocity = new Vector3(((velocetyXZY.x * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.x * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.y * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.y * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.z * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.x * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier));
                                        player.linearVelocity = new Vector3(velocetyLEFT_FORWARD.x * (-0.1f + fly_time), velocetyLEFT_FORWARD.y * (-0.1f + fly_time), velocetyLEFT_FORWARD.z * (-0.1f + fly_time));

                                    }
                                    else if (fly_l_r_present < 0)
                                    {
                                        //player.linearVelocity = new Vector3( ((velocetyXZY.x * (0.7f + fly_time + boost)) *fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.x * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.y * (0.7f + fly_time + boost))*fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.y * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.z * (0.7f + fly_time + boost))*fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.x * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier) );
                                        player.linearVelocity = new Vector3(velocetyRIGHT_FOREARD.x * (-0.1f + fly_time), velocetyRIGHT_FOREARD.y * (-0.1f + fly_time), velocetyRIGHT_FOREARD.z * (-0.1f + fly_time));


                                    }
                                    else
                                    {


                                        player.linearVelocity = new Vector3(velocetyXZY.x * (-0.1f + fly_time), velocetyXZY.y * (-0.1f + fly_time), velocetyXZY.z * (-0.1f + fly_time));
                                    }


                                }
                                else
                                {

                                    fastbackwards = true;

                                    if (fly_time < 0.3f)
                                    {
                                        fast_fly = false;
                                        player.linearVelocity = new Vector3(0, 0, 0);
                                    }
                                    else if (fly_time < 4)
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace - (Time.deltaTime * math.clamp(fly_time_bace * (4f * fly_decleration_modifier), 1, 1000)), 0, fly_time_bace);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                        player.linearVelocity /= (1 + ((Time.deltaTime * 3f)*fly_decleration_modifier));
                                        stanima -= 0.1f * Time.deltaTime;

                                    }
                                    else
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace - (Time.deltaTime * math.clamp(fly_time_bace * (8 * fly_decleration_modifier), 1, 1000)), 0, fly_time_bace);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                        player.linearVelocity /= (1 + ((Time.deltaTime * 10f)*fly_decleration_modifier));
                                        stanima -= 0.5f * Time.deltaTime;


                                    }


                                }
                            }
                            else
                            {
                                //-------------------------------------------------------------
                                //fly_time rate of change, the faster it changes the faster you speed up
                                //---------------------------------------------------------------
                                if (fast_fly == false)
                                {

                                    if (fly_time < 1)
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime) * fly_aceleration_modifier), 0f, 2f);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                    }
                                    else if (fly_time < 1.5f)
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime / 2) * fly_aceleration_modifier), 0f, 2f);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                    }
                                    else
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime / 8) * fly_aceleration_modifier), 0f, 2f);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                    }




                                    //-------------------------------------------------------------
                                    //pressing e puts you in fast fly mode
                                    //---------------------------------------------------------------
                                    if ( input2.Player.speed_up.triggered == true)
                                    {
                                        fast_fly = true;
                                        boost = 6f;

                                    }
                                }
                                else
                                {

                                    //slowly reduces boost
                                    if (boost > 0)
                                    {
                                        boost = Mathf.Clamp(boost - ((Time.deltaTime * 5f) * fly_aceleration_modifier), 0, 100);
                                    }

                                    if (fly_time < 2)
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime / 2f) * fly_aceleration_modifier), 1.5f, max_fast_fly);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));


                                    }
                                    else if (fly_time < 4)
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime / 3f) * fly_aceleration_modifier), 1.5f, max_fast_fly);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                    }
                                    else
                                    {
                                        fly_time_bace = Mathf.Clamp(fly_time_bace + ((Time.deltaTime / 4) * fly_aceleration_modifier), 1.5f, max_fast_fly);
                                        fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                    }
                                }


                                if (presentageUP2 < 0)
                                {
                                    if (fast_fly == true)
                                    {
                                        stanima -= (STANIMA_fast_fly_multiplier * Time.deltaTime);

                                    }
                                    else
                                    {
                                        stanima -= (STANIMA_slow_fly_multiplier * Time.deltaTime);

                                    }


                                }
                                else
                                {
                                    if (fast_fly == true)
                                    {
                                        stanima -= (STANIMA_fast_fly_multiplier + presentageUP2) * Time.deltaTime;

                                    }
                                    else
                                    {
                                        stanima -= (STANIMA_slow_fly_multiplier + presentageUP2) * Time.deltaTime;

                                    }


                                }





                                if (forward == 1 && side == 0)
                                {
                                    //fly forward code 

                                    if (fast_fly == false)
                                    {
                                        player.linearVelocity = new Vector3(velocetyXZY.x * (0.7f + fly_time), velocetyXZY.y * (0.7f + fly_time), velocetyXZY.z * (0.7f + fly_time));

                                    }
                                    else
                                    {
                                        player.linearVelocity = new Vector3(velocetyXZY.x * (0.7f + fly_time + boost), velocetyXZY.y * (0.7f + fly_time + boost), velocetyXZY.z * (0.7f + fly_time + boost));

                                    }



                                }
                                else if (forward == 1 && side != 0)
                                {
                                    //fly forward and sideways code

                                    if (side == (-1))
                                    {
                                        //fly forward and left code

                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present - (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);
                                        tilt = Mathf.Clamp((tilt + (Time.deltaTime * (25 * tilt_speed_multiplyer))), -60, 60);
                                    }
                                    else
                                    {
                                        //fly forward and right code

                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present + (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);
                                        tilt = Mathf.Clamp((tilt - (Time.deltaTime * (25 * tilt_speed_multiplyer))), -60, 60);

                                    }


                                    if (fast_fly == false)
                                    {

                                        player.linearVelocity = new Vector3(velocetyXZY.x * (0.7f + fly_time), velocetyXZY.y * (0.7f + fly_time), velocetyXZY.z * (0.7f + fly_time));

                                    }
                                    else
                                    {
                                        if (fly_l_r_present > 0)
                                        {
                                            //player.linearVelocity = new Vector3(((velocetyXZY.x * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.x * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.y * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.y * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.z * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier) + ((velocetyRIGHT.x * (Mathf.Abs(fly_l_r_present))) * fast_fly_forward_turn_speed_multiplier));
                                            player.linearVelocity = new Vector3(velocetyRIGHT_FOREARD.x * (0.7f + fly_time + boost), velocetyRIGHT_FOREARD.y * (0.7f + fly_time + boost), velocetyRIGHT_FOREARD.z * (0.7f + fly_time + boost));

                                        }
                                        else
                                        {
                                            //player.linearVelocity = new Vector3( ((velocetyXZY.x * (0.7f + fly_time + boost)) *fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.x * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.y * (0.7f + fly_time + boost))*fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.y * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier), ((velocetyXZY.z * (0.7f + fly_time + boost))*fast_fly_forward_turn_forward_multiplier) + ((velocetyLEFT.x * (Mathf.Abs(fly_l_r_present)))*fast_fly_forward_turn_speed_multiplier) );
                                            player.linearVelocity = new Vector3(velocetyLEFT_FORWARD.x * (0.7f + fly_time + boost), velocetyLEFT_FORWARD.y * (0.7f + fly_time + boost), velocetyLEFT_FORWARD.z * (0.7f + fly_time + boost));


                                        }
                                    }



                                }
                                else if (side == 1 && forward == 0)
                                {
                                    //fly right code

                                    if (fast_fly == true)
                                    {
                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present + (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);
                                        tilt = Mathf.Clamp((tilt - (Time.deltaTime * (25 * tilt_speed_multiplyer))), -60, 60);

                                        player.linearVelocity = new Vector3((velocetyXZY.x * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier, (velocetyXZY.y * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier, (velocetyXZY.z * (0.7f + fly_time + boost))) * fast_fly_forward_turn_forward_multiplier;

                                    }
                                    else
                                    {



                                        if (fly_l_r_present < -0.1f)
                                        {
                                            fly_l_r_present = Mathf.Clamp(fly_l_r_present + (Time.deltaTime * (8 * Left_right_fly_momentum_change_speed_multipler)), -1, 0);
                                            player.linearVelocity = new Vector3(velocetyLEFT.x * (fly_l_r_present * (-1.5f)), velocetyLEFT.y * (fly_l_r_present * (-1)), velocetyLEFT.z * (fly_l_r_present * (-1)));

                                        }
                                        else
                                        {
                                            fly_l_r_present = Mathf.Clamp(fly_l_r_present + (Time.deltaTime * (2 * Left_right_fly_momentum_change_speed_multipler)), 0, 1);
                                            player.linearVelocity = new Vector3(velocetyRIGHT.x * (fly_l_r_present * 1.5f), velocetyRIGHT.y * (fly_l_r_present), velocetyRIGHT.z * (fly_l_r_present));

                                        }


                                    }

                                }
                                else if (side == -1 && forward == 0)
                                {
                                    //fly left code


                                    //sets the presentige the player moves left



                                    if (fast_fly == true)
                                    {
                                        fly_l_r_present = Mathf.Clamp(fly_l_r_present - (Time.deltaTime * Left_right_fly_momentum_change_speed_multipler), -1.5f, 1.5f);
                                        tilt = Mathf.Clamp((tilt + (Time.deltaTime * (25 * tilt_speed_multiplyer))), -60, 60);

                                        player.linearVelocity = new Vector3((velocetyXZY.x * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier, (velocetyXZY.y * (0.7f + fly_time + boost)) * fast_fly_forward_turn_forward_multiplier, (velocetyXZY.z * (0.7f + fly_time + boost))) * fast_fly_forward_turn_forward_multiplier;

                                    }
                                    else
                                    {
                                        if (fly_l_r_present > 0.1f)
                                        {
                                            fly_l_r_present = Mathf.Clamp(fly_l_r_present - (Time.deltaTime * (8 * Left_right_fly_momentum_change_speed_multipler)), 0, 1);
                                            player.linearVelocity = new Vector3(velocetyRIGHT.x * (fly_l_r_present * 1.5f), velocetyRIGHT.y * (fly_l_r_present), velocetyRIGHT.z * (fly_l_r_present));

                                        }
                                        else
                                        {
                                            fly_l_r_present = Mathf.Clamp(fly_l_r_present - (Time.deltaTime * (2 * Left_right_fly_momentum_change_speed_multipler)), -1, 0);
                                            player.linearVelocity = new Vector3(velocetyLEFT.x * (fly_l_r_present * (-1.5f)), velocetyLEFT.y * (fly_l_r_present * (-1)), velocetyLEFT.z * (fly_l_r_present * (-1)));

                                        }









                                    }

                                }




                            }



                        }
                        else
                        {
                            if (fast_fly == false)
                            {
                                fly_time_bace = 0;
                                fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                fast_fly = false;
                                player.linearVelocity = new Vector3(0, 0, 0);
                            }
                            else
                            {
                                if (fly_time < 0.5f)
                                {
                                    fast_fly = false;
                                }

                                //slows fly_time 
                                fly_time_bace = Mathf.Clamp(fly_time_bace - (Time.deltaTime * Mathf.Clamp((fly_time_bace / (4 * fly_decleration_modifier)), 1f, 1000)), 0, MAX_stanima);
                                fly_time = fly_speed_mutliplier * (fly_time_bace / (tired + 1));

                                player.linearVelocity /= (1 + (Time.deltaTime));


                            }



                            stanima -= STANIMA_stand_fly_multiplier * Time.deltaTime;



                        }

                    }






                    break;
                case 'g':
                    falling = 0;
                    tilt = 0;
                    camera_correct = 0;
                    dragon.rotation = Quaternion.Euler((fakepoint.rotation.eulerAngles.x) - 5, fakepoint.rotation.eulerAngles.y, tilt);

                    if (energy_draining == false)
                    {
                        if (just_switched <= 0)
                        {
                            stanima -= Time.deltaTime * STANIMA_glide_multiplier * (1 / ((netted * 1) + 1));

                        }
                        else
                        {
                            stanima += Time.deltaTime * (STANIMA_glide_multiplier);
                            just_switched -= Time.deltaTime;

                        }
                    }



                    if (point.rotation.eulerAngles.x > 9 && point.rotation.eulerAngles.x < 90)
                    {

                        player.useGravity = false;

                        float presentageUP = (Mathf.Clamp(((point.localRotation.eulerAngles.x) - 10), 0, 90) / 90);

                         //print(presentageUP);

                        //  print(" step 1 " + (point.localRotation.eulerAngles.x));
                        //  print(" step 2 " + ((point.localRotation.eulerAngles.x)-5));

                        //  print(" step 3 " + Mathf.Clamp(((point.localRotation.eulerAngles.x) - 5), 0, 90));

                        if (TOTALMOMENTUM < 8)
                        {
                            TOTALMOMENTUM = Mathf.Clamp(TOTALMOMENTUM + ((Time.deltaTime * 0.8f) * Mathf.Abs(presentageUP)), 0.3f, 13);

                        }
                        else
                        {
                            if (presentageUP < 0.35)
                            {
                                TOTALMOMENTUM = Mathf.Clamp(TOTALMOMENTUM - (Time.deltaTime * 0.8f), 0.3f, 13);

                            }
                            else
                            {
                                TOTALMOMENTUM = Mathf.Clamp(TOTALMOMENTUM + ((Time.deltaTime * 0.8f) * Mathf.Abs(presentageUP)), 0.3f, 13);

                            }

                        }

                        momentumDown = TOTALMOMENTUM * presentageUP;
                        momentumforward = TOTALMOMENTUM * (1 - presentageUP);

                        //  print("step 4 " + presentageUP);


                        //  print(" Momentum change " + (0.1f * presentageUP));


                    }
                    else
                    {
                        float presentageUP = 0;
                        if (point.localRotation.eulerAngles.x > 91)
                        {
                            presentageUP = (((point.localRotation.eulerAngles.x) - 190) / 90);

                        }
                        else
                        {
                            presentageUP = (((point.localRotation.eulerAngles.x) - 10) / 90);

                        }



                        // print("A");


                        TOTALMOMENTUM = Mathf.Clamp(TOTALMOMENTUM - ((Time.deltaTime * 1.8f) * Mathf.Abs(presentageUP)), 0.3f, 13);

                        if (TOTALMOMENTUM <= 0.5f)
                        {
                            mode = 'w';
                        }
                        else
                        {
                            player.useGravity = false;

                        }
                        momentumDown = TOTALMOMENTUM * presentageUP;
                        momentumforward = math.abs(TOTALMOMENTUM * (1 - presentageUP));


                    }

                    if (player.useGravity == false)
                    {

                        player.linearVelocity = new Vector3(velocetyXZY.x * momentumforward, velocetyXZY.y * (momentumDown), velocetyXZY.z * momentumforward);
                    }
                    else
                    {

                        player.linearVelocity = new Vector3(velocetyXZY.x * (momentumforward), player.linearVelocity.y, velocetyXZY.z * momentumforward);

                    }
                    break;


            }
        }
     

        if (canfly > 0)
        {
           
           canfly = Mathf.Clamp(canfly- Time.deltaTime,0,10000);
            
           
        }



    }


   
}