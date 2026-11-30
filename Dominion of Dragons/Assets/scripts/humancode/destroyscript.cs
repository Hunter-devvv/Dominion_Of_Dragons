using UnityEngine;

public class destroyscript : MonoBehaviour
{
    static GameObject curobj;
    void Start()
    {
        curobj = gameObject;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("camp") || collision.gameObject.CompareTag("city"))
        {
            //code
        }
    }
}
