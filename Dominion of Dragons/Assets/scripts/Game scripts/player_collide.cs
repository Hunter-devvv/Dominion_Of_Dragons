using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class player_collide : MonoBehaviour
{
    public Movement player_move;
    public stats stat;

    public int collideing=0;
    public int collideing_old = 0;

    public LayerMask mask;
    void Start()
    {
        collideing = 0;
        collideing_old = 0;
    }
    void Update()
    {
        if (collideing > 0)
        {

            if (Physics.OverlapBox(gameObject.transform.position, new Vector3(gameObject.transform.lossyScale.x / 2, gameObject.transform.lossyScale.y / 2, gameObject.transform.lossyScale.z / 2), gameObject.transform.rotation, mask).Length == 0)
            {
                collideing = 0;
            }

        }

        if (collideing < 0)
        {
            collideing = 0;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        collideing_old = collideing;
        collideing++;
        if (player_move.mode == 'f')
        {

            if (player_move.fast_fly == true)
            {
                if (player_move.fly_time > 6)
                {
                    player_move.mode = 'w';
                    player_move.canfly = 10;
                    stat.health -= 15;
                    print("hit 3");
                    player_move.fly_time = 0;

                }
                else if (player_move.fly_time > 3)
                {
                    player_move.mode = 'w';
                    player_move.canfly = 5;
                    print("hit 2");
                    player_move.fly_time = 0;


                }
                else
                {
                    player_move.mode = 'w';
                    print("hit 1");
                    player_move.fly_time = 0;


                }
            }
        }

        if (player_move.mode == 'g')
        {
            player_move.mode = 'w';
            player_move.fly_time = 0;


        }
    }

    public void OnTriggerExit(Collider collision)
    {
        collideing_old = collideing;
        collideing--;

        if (collideing < 0)
        {
            collideing = 0;
        }
    }
}
