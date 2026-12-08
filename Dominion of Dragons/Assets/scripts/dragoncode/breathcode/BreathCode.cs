using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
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
    public Vector3 hitpoint;

    

    void Start()
    {
        breathcode = GetComponent<BreathCode>();
        player = gameObject;
        StartCoroutine(buildtimmer());
    }
    float speed = 10f;
   public void Update()
   {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            float step = speed * Time.deltaTime;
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
            transform.position = Vector3.MoveTowards(transform.position, hitpoint, step);
        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            damagecollider.SetActive(false);
        }
   }

    IEnumerator buildtimmer()
    {
        yield return new WaitForSeconds(0.5f);
        timer = 0.5f;
        StartCoroutine(buildtimmer());
    }

    void OnCollisionExit(Collision collision)
    {
        Targeteffect = collision.gameObject;
        Targeteffect.GetComponent<breathvisualmovement>().raypos = hitpoint;
    }
}
