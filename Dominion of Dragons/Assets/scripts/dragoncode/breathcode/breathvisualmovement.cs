using UnityEngine;

public class breathvisualmovement : MonoBehaviour
{
    public BreathCode breathcode;
   public Vector3 raypos;
    public GameObject player;
    public float particlespeed = 1.0f;
    private void Start()
    {
        player = GameObject.Find("playertemp");
        breathcode = player.GetComponent<BreathCode>();
    }
    void Update()
    {
        float step = particlespeed * Time.deltaTime;
        //transform.position = raypos;
        transform.position = Vector3.MoveTowards(transform.position, raypos, step);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        Destroy(gameObject);
    }
}
