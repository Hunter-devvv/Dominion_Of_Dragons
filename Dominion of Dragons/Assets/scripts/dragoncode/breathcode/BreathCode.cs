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

   public void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            playerpos = transform.position;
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
    }

    IEnumerator buildtimmer()
    {
        yield return new WaitForSeconds(0.5f);
        timer = 0.5f;
        StartCoroutine(buildtimmer());
    }
}
