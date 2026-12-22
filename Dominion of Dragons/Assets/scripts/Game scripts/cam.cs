using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
using UnityEngine.InputSystem;


public class CAMERA : MonoBehaviour
{
    [Header("asighned objects/components vareables")]

    public Movement mmovement;

    public SkinnedMeshRenderer player_mesh;

    public Camera cam;

    public Transform camrotation;
    public Transform fake_camRotation;
    public Transform meshurer;
    public Transform FAKECAM;
    public Transform meshurer2;
    public Movement player_movement;

    public stats player_stats;
    public Transform l_cam;
    public Transform r_cam;

    public Transform l_cam_f;
    public Transform r_cam_f;

    public PlayerInput controler_input;
    private CONTROLLER input2;

    public GameObject data_object;
    public Data_save data_script;

    [Header("DEBUGGING/VIEWING VAREABLES")]
    public bool cam_colllide = false;
    public float desiredCampos;
    public bool Previus_cam_collide = false;
    public float mousescroll2;

    public Vector3 mousescroll;

    public Vector3 oldmousepos;
    public Vector2 scrollweel;
    public float thingy;

    public float minimum_zoom_real;

    public float maximum_zoom_real;
    
    public bool tilt_started = false;


    public bool camera_locked=true;

    public Vector2 delta=new Vector2(0,0);
    [Header("EDITABLE VAREABLES")]

    public float minimum_zoom = -4f;
    public float max_zoom = -50;



    public float mousesensitivity = 1;

    [Header("set from anywhere between 0.2 and 1")]

    public float tilt_turn_camera_ofset_multiplier = 1;

   [Header("can be any number")]

    public float tilt_cam_rotate_speed = 1;

    // Start is called before the first frame update

    private void Awake()
    {
        input2 = new CONTROLLER();
        input2.Player.Enable();
    }
    void Start()
    {
        player_mesh.enabled = false;
        StartCoroutine(LOOK());

        minimum_zoom_real = 0;
        maximum_zoom_real = -0.5f;
        delta = new Vector2(0,0);
        camera_locked = true;
        tilt_started = false;
        oldmousepos = Input.mousePosition;
        mousescroll = new Vector3(0, 0, 0);
        desiredCampos = cam.transform.localPosition.z;
        cam_colllide = false;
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

    // Update is called once per frame
    void Update()
    {
        if (minimum_zoom_real == 0 && player_stats.Hached == true)
        {
            player_mesh.enabled = true;

            minimum_zoom_real = minimum_zoom;
            maximum_zoom_real = max_zoom;
        }
         delta = Mouse.current.delta.ReadValue();
        delta += input2.Player.look.ReadValue<Vector2>();

        if (data_script)
        {
            if (data_script.camera_y_axis_invert == true && player_movement.mode!='w')
            {
                delta.y *= (-1);
            }
        }
     

        if (camera_locked==true)
        {
        
                Cursor.lockState = CursorLockMode.Locked;

            Cursor.visible = false;

            if (input2.Player.lockunlock_cursor.triggered == true)
            {
                camera_locked = false;
            }

        }
        else
        {
           
                Cursor.lockState = CursorLockMode.None;

                Cursor.visible = true;

            if (input2.Player.lockunlock_cursor.triggered==true)
            {
                camera_locked = true;
            }

        }


        mousescroll2 = Input.GetAxis("Mouse ScrollWheel");
       if (input2.Player.zoom_in.IsInProgress())
        {
            mousescroll2 += 1.6f * Time.deltaTime;
        }
       else if (input2.Player.zoom_out.IsInProgress())
        {
            mousescroll2 -= 1.6f*Time.deltaTime;


        }
        thingy = camrotation.rotation.eulerAngles.x;

        if (delta.x!=0 || delta.y!=0)
        {

           // mousescroll = Input.mousePosition - oldmousepos;
            mousescroll = new Vector3(delta.x*mousesensitivity, delta.y*mousesensitivity, 0);

            if (camrotation.rotation.eulerAngles.x > 70 && (mousescroll.y*  (-0.3f)  ) > 0 && camrotation.rotation.eulerAngles.x < 100)
             {
                mousescroll.y = 0;
            }
            if (camrotation.rotation.eulerAngles.x < 285 && (mousescroll.y * -0.3f) < 0 && camrotation.rotation.eulerAngles.x > 100)
            {

                mousescroll.y = 0;
            }
        }
        else
        {
            mousescroll = new Vector3(0, 0, 0);
        }


             if (camera_locked == true)
            {

                if (player_movement.tilt > 1 && (player_movement.fast_fly == false || (player_movement.fast_fly == true && player_movement.forward == 0)))
                {
                    tilt_started = true;
                    camrotation.rotation = Quaternion.Euler(camrotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - ((((player_movement.tilt - 1) / 2) * tilt_cam_rotate_speed) * tilt_turn_camera_ofset_multiplier), 0);
                    fake_camRotation.rotation = Quaternion.Euler(fake_camRotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - (((player_movement.tilt - 1) / 2) * tilt_cam_rotate_speed), 0);

                }
                else if (player_movement.tilt < (-1) && (player_movement.fast_fly == false || (player_movement.fast_fly == true && player_movement.forward == 0)))
                {
                    tilt_started = true;
                    camrotation.rotation = Quaternion.Euler(camrotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - ((((player_movement.tilt - 1) / 2) * tilt_cam_rotate_speed) * tilt_turn_camera_ofset_multiplier), 0);
                    fake_camRotation.rotation = Quaternion.Euler(fake_camRotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - (((player_movement.tilt - 1) / 2) * tilt_cam_rotate_speed), 0);
                }
                else if (player_movement.camera_correct != 0 && player_movement.mode=='w')
                {
                    tilt_started = true;
                    camrotation.rotation = Quaternion.Euler(camrotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - ((player_movement.camera_correct * tilt_cam_rotate_speed) * tilt_turn_camera_ofset_multiplier), 0);
                    fake_camRotation.rotation = Quaternion.Euler(fake_camRotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f) - (player_movement.camera_correct * tilt_cam_rotate_speed), 0);
                    player_movement.camera_correct = 0;
                }
            

            //ether they are going slow and going forward and sideways, or they are going fast, and just going sideways.
          
            else
            {

                if (tilt_started == false)
                {
                    camrotation.rotation = Quaternion.Euler(camrotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f), 0);
                    fake_camRotation.rotation = camrotation.rotation;
                }
                else
                {
                    fake_camRotation.rotation = Quaternion.Euler(fake_camRotation.rotation.eulerAngles.x + (mousescroll.y * -0.3f), fake_camRotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f), 0);

                    float camroation_Y_Current = camrotation.rotation.eulerAngles.y + (mousescroll.x * 0.3f);
                    float Fake_camroation_Y_Current = fake_camRotation.rotation.eulerAngles.y;

                    float cam_dif = Fake_camroation_Y_Current - camroation_Y_Current;




                    camrotation.rotation = Quaternion.Euler(fake_camRotation.rotation.eulerAngles.x, camroation_Y_Current + (cam_dif * Time.deltaTime), 0);

                    camroation_Y_Current = camrotation.rotation.eulerAngles.y;
                    Fake_camroation_Y_Current = fake_camRotation.rotation.eulerAngles.y;
                    cam_dif = Mathf.Abs(Fake_camroation_Y_Current - camroation_Y_Current);

                    if (cam_dif <= 0.1f)
                    {
                        tilt_started = false;
                    }

                }
            }
            }

            
            //zoom code
        
        if (mousescroll2 < 0)
        {
            if (cam.transform.localPosition.z >= -35)
            {
                desiredCampos = desiredCampos + (mousescroll2 * 3);
                FAKECAM.localPosition = new Vector3(0, 0, desiredCampos);

                if (cam_colllide == false)
                {
                    if (Previus_cam_collide == false)
                    {
                        if (desiredCampos == (cam.transform.localPosition.z + (mousescroll2 * 3)))
                        {
                            cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(desiredCampos, maximum_zoom_real,minimum_zoom_real));

                        }
                        else
                        {
                            if ((mousescroll2 * 3) > cam.transform.localPosition.z)
                            {
                                cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp((cam.transform.localPosition.z + cam.transform.localPosition.z+ cam.transform.localPosition.z+ desiredCampos) / 4,maximum_zoom_real,minimum_zoom_real));

                            }
                            else
                            {
                                desiredCampos = cam.transform.localPosition.z + (mousescroll2 * 3);
                                cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(desiredCampos,maximum_zoom_real,minimum_zoom_real));

                            }

                        }

                    }
                    else
                    {

                    }


                }
                else
                {
                    float distancethinguy = Mathf.Abs(cam.transform.localPosition.z);

                    if (distancethinguy > 8)
                    {
                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp( cam.transform.localPosition.z + (0.3f),maximum_zoom_real,minimum_zoom_real));

                    }
                    else if (distancethinguy > 2)
                    {

                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(cam.transform.localPosition.z + (0.1f),maximum_zoom_real,minimum_zoom_real) );
                    }
                    else
                    {
                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(cam.transform.localPosition.z + (0.05f),maximum_zoom_real,minimum_zoom_real));

                    }



                }


            }

        }
        else
        {
            if (cam.transform.localPosition.z <= -1.8)
            {
                desiredCampos = desiredCampos + (mousescroll2 * 3);
                FAKECAM.localPosition = new Vector3(0, 0, desiredCampos);
                

                if (cam_colllide == false)
                {
                    
                    if (Previus_cam_collide == false)
                    {
                        if (desiredCampos == (cam.transform.localPosition.z + (mousescroll2 * 3)))
                        {
                            cam.transform.localPosition = new Vector3(0, 0, desiredCampos);

                        }
                        else
                        {
                            if ((mousescroll2 * 3) > cam.transform.localPosition.z)
                            {
                                cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp((cam.transform.localPosition.z+ cam.transform.localPosition.z+ cam.transform.localPosition.z + desiredCampos) / 4,maximum_zoom_real,minimum_zoom_real));

                            }
                            else
                            {
                                desiredCampos = cam.transform.localPosition.z + (mousescroll2 * 3);
                                cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(desiredCampos, maximum_zoom_real, minimum_zoom_real));

                            }

                        }

                    }
                    


                }
                else
                {
                    float distancethinguy = Mathf.Abs(cam.transform.localPosition.z);

                    if (distancethinguy > 8)
                    {
                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(cam.transform.localPosition.z + (0.3f),maximum_zoom_real,minimum_zoom_real));

                    }
                    else if (distancethinguy > 2)
                    {

                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(cam.transform.localPosition.z + (0.1f),maximum_zoom_real,minimum_zoom_real));
                    }
                    else
                    {
                        cam.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(cam.transform.localPosition.z + (0.05f),maximum_zoom_real,minimum_zoom_real));

                    }







                }


            }
        }


        oldmousepos = Input.mousePosition;

        meshurer.position = new Vector3((cam.transform.position.x + camrotation.position.x) / 2, (cam.transform.position.y + camrotation.position.y) / 2, (cam.transform.position.z + camrotation.position.z) / 2);
        meshurer.rotation = camrotation.rotation;
        float distanceX = Mathf.Abs(cam.transform.position.x - camrotation.position.x);
        float distanceZ = Mathf.Abs(cam.transform.position.z - camrotation.position.z);
        float distanceY = Mathf.Abs(cam.transform.position.y - camrotation.position.y);


        float distance = MathF.Cbrt( (distanceX*distanceX*distanceX) + (distanceY * distanceY * distanceY) + (distanceZ * distanceZ * distanceZ));

        meshurer.localScale = new Vector3(0.3f, 0.3f, distance);
        BoxCollider camlook_hitbox = meshurer.gameObject.GetComponent<BoxCollider>();


        meshurer2.position = new Vector3((FAKECAM.position.x + camrotation.position.x) / 2, (FAKECAM.position.y + camrotation.position.y) / 2, (FAKECAM.position.z + camrotation.position.z) / 2);
        meshurer2.rotation = camrotation.rotation;
        float distanceX2 = Mathf.Abs(FAKECAM.position.x - camrotation.position.x);
        float distanceZ2 = Mathf.Abs(FAKECAM.position.z - camrotation.position.z);
        float distanceY2 = Mathf.Abs(FAKECAM.position.y - camrotation.position.y);


        float distance2 = MathF.Cbrt((distanceX2 * distanceX2 * distanceX2) + (distanceY2 * distanceY2 * distanceY2) + (distanceZ2 * distanceZ2 * distanceZ2));

        meshurer2.localScale = new Vector3(0.3f, 0.3f, desiredCampos);
        BoxCollider camlook_hitbox2 = meshurer2.gameObject.GetComponent<BoxCollider>();

        Transform cp = cam.transform;
        float CP_d = cam.transform.localPosition.z;
        r_cam.localPosition = new Vector3(CP_d, 0, 0);

        l_cam.localPosition = new Vector3(CP_d*-1, 0, 0);


        float present_left_right = (MathF.Abs(player_movement.fly_l_r_present) / 1.5f);

        r_cam_f.localPosition = new Vector3(CP_d* present_left_right, 0, CP_d );

        l_cam_f.localPosition = new Vector3((CP_d * -1)*present_left_right, 0, CP_d);

       
    }


}