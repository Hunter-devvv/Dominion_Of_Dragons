using UnityEngine;

public class breathvisualmovement : MonoBehaviour
{
    public BreathCode breathcode;
   public Vector3 raypos = new(1f,1f,1f);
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
    private void FixedUpdate()
    {
        Vector3 destroypos = new(0f, 0f, 0f);
        if (raypos == destroypos)
        {
            Destroy(gameObject);
        }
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
