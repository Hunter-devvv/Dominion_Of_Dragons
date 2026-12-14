using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.UI.Image;

public class BreathCode : MonoBehaviour
{
    public GameObject breath; //breath effect
    public GameObject player; //player
    public GameObject damagecollider; //damage hitbox
    public float distancemax = 1000f; //the max distance for the ray
    public Vector3 playerpos;
    public float timer = 0f;
    public float timerlimit = 0f; //the max timer, used for damage and effect timer
    public Vector3 hitpoint = new(1f, 1f, 1f);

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
        
        if (Input.GetKey(KeyCode.Mouse0))
        {
            if (Targeteffect == null)
            { Debug.Log("didn't get obj"); }
            damagecollider.SetActive(true);
            playerpos = player.transform.position;
            Vector3 fwd = transform.TransformDirection(Vector3.forward);
            if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, distancemax))
            {
                Debug.DrawRay(transform.position, fwd * distancemax, Color.yellow);
                hitpoint = hit.point;
                Debug.Log("hit point = " + hitpoint);
            }
            if (timer == timerlimit)
            {
                timer = 0;
                Instantiate(breath, playerpos, transform.rotation);
            }

        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            damagecollider.SetActive(false);
        }
    }


    IEnumerator Buildtimmer()
    {
        yield return new WaitForSeconds(timerlimit);
        timer = timerlimit;
        StartCoroutine(Buildtimmer());
    }

    public GameObject Targeteffect;  //the breath effect obj, used to set the transform for that
    void OnCollisionExit(Collision collision)
    {
        Targeteffect = collision.gameObject;
        Targeteffect.GetComponent<breathvisualmovement>().raypos = hitpoint;
    }

}
