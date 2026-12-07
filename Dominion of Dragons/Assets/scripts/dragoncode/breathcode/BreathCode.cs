using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.Image;

public class BreathCode : MonoBehaviour
{
    public BreathCode breathcode;
    public GameObject breath;
    public GameObject player;
    public float distancemax = 1000f;

    

    void Start()
    {
        breathcode = GetComponent<BreathCode>();
        player = gameObject;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            Vector3 playerpos = transform.position;
            Vector3 fwd = transform.TransformDirection(Vector3.forward);
            if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, distancemax))
            {
                Debug.DrawRay(transform.position, fwd * distancemax, Color.yellow);
                Vector3 hitpoint = hit.point;
                Debug.Log("hit point = " + hitpoint);
                //test thing
            }
            Instantiate(breath, playerpos, transform.rotation);
        }
    }
}
