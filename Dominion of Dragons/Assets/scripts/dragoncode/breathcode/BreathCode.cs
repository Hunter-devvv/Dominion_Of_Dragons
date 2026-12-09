using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.UI.Image;

public class BreathCode : MonoBehaviour
{
    public BreathCode breathcode;
    public GameObject breath;
    public GameObject player;
    public GameObject damagecollider;
    public GameObject Targeteffect;
    public float distancemax = 1000f;
    public Vector3 playerpos;
    public float timer = 0;
    public float breathtimermax = 0.3f;
    public Vector3 hitpoint = new(1f,1f,1f);

    

    void Start()
    {
        breathcode = GetComponent<BreathCode>();
        player = gameObject;
        StartCoroutine(buildtimmer());
    }
   public float speed = 10f;
   public void Update()
   {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            
            damagecollider.SetActive(true);
            playerpos = player.transform.position;
            Vector3 fwd = transform.TransformDirection(Vector3.forward);
            if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, distancemax))
            {
                Debug.DrawRay(transform.position, fwd * distancemax, Color.yellow);
                hitpoint = hit.point;
                Debug.Log("hit point = " + hitpoint);
                //test thing
            }
            if (timer == 0.5)
            {
                timer = 0;
                Instantiate(breath, playerpos, transform.rotation);
            }
            
        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            damagecollider.SetActive(false);
        }
        float step = speed * Time.deltaTime;
        Vector3 movetoo = new(-200f, 93.6147f, 12.0893f);
        transform.position = Vector3.MoveTowards(transform.position, movetoo, step);
    }


    IEnumerator buildtimmer()
    {
        yield return new WaitForSeconds(0.2f);
        timer = 0.5f;
        StartCoroutine(buildtimmer());
    }

    void OnCollisionExit(Collision collision)
    {
        Targeteffect = collision.gameObject;
        Targeteffect.GetComponent<breathvisualmovement>().raypos = hitpoint;
    }
}
