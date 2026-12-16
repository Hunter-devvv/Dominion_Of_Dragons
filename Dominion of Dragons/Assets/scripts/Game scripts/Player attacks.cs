using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Playerattacks : MonoBehaviour
{

    [Header("asighned vareables")]
    public Movement player_movement;
    public stats player_stats;

    public LayerMask enemys;

    public Rigidbody player;
    public PlayerInput controler_input;
    private CONTROLLER input2;

    public Transform local_move;



    [Header("deugging vareables")]

    public float cooldown;

    public bool attacking;

    [Header("changeable vareables")]

    public float dmg;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        input2 = new CONTROLLER();
    }
    void Start()
    {
        attacking = false;
        cooldown = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown > 0)
        {
            cooldown = Mathf.Clamp(cooldown - Time.deltaTime, 0, 999999);
        }

        if (Input.GetMouseButtonDown(1) || input2.Player.basic_attack.triggered == true)
        {
            if (attacking == false && cooldown <= 0)
            {
                StartCoroutine(attack());
            }
        }
    }

    IEnumerator attack()
    {
        attacking = true;
        yield return new WaitForSeconds(0.1f);

        local_move.localPosition = new Vector3(0, 0, 2);

        Physics.OverlapSphere(local_move.position,2f);
        attacking = false;

        cooldown = 0.5f;
    }
}
