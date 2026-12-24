using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.UI.Image;

public class BreathCode : MonoBehaviour
{
    public GameObject breath; //breath effect
    public GameObject player; //player
    public GameObject damagecollider; //damage hitbox

    public GameObject ice_vfx;

    public GameObject fire_vfx;
    public GameObject damageorb;

    public stats player_stats;

    public float distancemax = 1000f; //the max distance for the ray
    public Vector3 playerpos;
    public float timer = 0f;
    public float timerlimit = 0f; //the max timer, used for damage and effect timer
    public Vector3 hitpoint = new(1f, 1f, 1f);
    public Vector3 testtransform = new(1f, 1f, 1f);
    public bool Flamebreath = true;
    public bool iceBreath = false;
    public bool lightnighbreath = false;
    public Color lightnighingcolor = Color.white;
    public Color flamecolor = Color.white;
    public Color snowcolor = Color.white;
    public PlayerInput controler_input;
    private CONTROLLER input2;
    private void Awake()
    {
        input2 = new CONTROLLER();
        input2.Player.Enable();
    }
    void Start()
    {
        player = gameObject;
        StartCoroutine(Buildtimmer());
        //damagecollider = GameObject.Find("hitbox"); would like to have something that does this, but when the model changes, will need to change it, so WIP
        damagecollider.SetActive(false);
    }
    public float speed = 10f;
    public void Update()
    {
        Renderer rend = damagecollider.GetComponent<Renderer>();
        
        if (Input.GetKeyUp(KeyCode.Mouse0) || input2.Player.breath_weapon.WasReleasedThisFrame())
        {
            damagecollider.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha1) || input2.Player.next_breath.triggered==true) { Flamebreath = true; iceBreath = false; lightnighbreath = false; Debug.Log("flamebreath");}
        if (Input.GetKeyDown(KeyCode.Alpha2)) { lightnighbreath = true; Flamebreath = false; iceBreath = false; Debug.Log("Lightbreath");}
        if (Input.GetKeyDown(KeyCode.Alpha3) || input2.Player.previus_breath.triggered == true) { iceBreath = true; lightnighbreath = false; Flamebreath = false; Debug.Log("icebreath");}
        if ((Input.GetKey(KeyCode.Mouse0)||input2.Player.breath_weapon.inProgress) && player_stats.stanima_breath>0)
        {
            damagecollider.SetActive(true);
            player_stats.stanima_breath = Mathf.Clamp(player_stats.stanima_breath- (Time.deltaTime * 12),0,player_stats.stanima_breath_max);

            if (player_stats.stanima_breath == 0)
            {
                player_stats.stanima_rechargeing = 6;

            }
            else if (player_stats.stanima_breath < player_stats.stanima_breath_max * 0.25)
            {

                player_stats.stanima_rechargeing = 3;
            }
            else
            {
                player_stats.stanima_rechargeing = 1.5f;

            }
            if (iceBreath == true)
            {
                ice_vfx.SetActive(true);
                fire_vfx.SetActive(false);

            }
            else if (Flamebreath == true)
            {
                ice_vfx.SetActive(false);
                fire_vfx.SetActive(true);
            }
            else if (lightnighbreath == true)
            {
                ice_vfx.SetActive(false);
                fire_vfx.SetActive(false);
            }
           
        }
        if (lightnighbreath == true)
        {
            playerpos = player.transform.position;
            Vector3 fwd = transform.TransformDirection(Vector3.forward);

            if (Input.GetKeyUp(KeyCode.Mouse0))
            {
                if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, distancemax))
                {
                    hitpoint = hit.point;
                    Debug.Log("hit point = " + hitpoint);
                }
                Instantiate(damageorb, hitpoint, Quaternion.identity);
                damageorb.transform.localScale = testtransform;
            }
        }
    }


    IEnumerator Buildtimmer()
    {
        yield return new WaitForSeconds(timerlimit);
        timer = timerlimit;
        StartCoroutine(Buildtimmer());
    }

    public GameObject Targeteffect2;  //the breath effect obj, used to set the transform for that
    //private void OnTriggerExit(Collider other)
    //{
    //    Debug.Log("Exitdebug");
    //    Targeteffect2 = other.gameObject;
    //    Targeteffect2.GetComponent<breathvisualmovement>().raypos = hitpoint;
    //}
}
