using UnityEngine;

public class breathvisualmovement : MonoBehaviour
{
    public BreathCode breathcode;
    Vector3 raypos;
    public GameObject player;
    private void Start()
    {
        player = breathcode.player;
        breathcode = player.GetComponent<BreathCode>();
    }
    void Update()
    {
        raypos = breathcode.hitpoint;
        transform.position = raypos;
    }

}
