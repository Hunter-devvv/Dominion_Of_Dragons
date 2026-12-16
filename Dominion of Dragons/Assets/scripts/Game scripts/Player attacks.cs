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

    public float knockback_multiplier;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        input2 = new CONTROLLER();
        input2.Player.Enable();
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

        local_move.localPosition = new Vector3(0, 0, 2f);

       Collider[] hit= Physics.OverlapSphere(local_move.position,3f,enemys);

        print("step1");
        foreach (Collider enemy in hit)
        {
            if (enemy.gameObject.CompareTag("enemy"))
            {
                print("step2");
                Rigidbody enemy_rb = enemy.gameObject.GetComponent<Rigidbody>();

                Vector2 dis_xyz = new Vector2(enemy_rb.position.x - player.position.x, enemy_rb.position.z - player.position.z);

                dis_xyz = (dis_xyz.normalized) * knockback_multiplier;
                print(dis_xyz);

                enemy_rb.AddForce(dis_xyz.x, 0, dis_xyz.y);

                Enemy_script Enemy_script = enemy.gameObject.GetComponent<Enemy_script>();

                Enemy_script.helth_current -= dmg;
            }
          

            
        }

        attacking = false;


        print("step3");









        cooldown = 0.5f;
    }
}
