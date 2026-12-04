using UnityEngine;

public class player_collide : MonoBehaviour
{
    public Movement player_move;
    public stats stat;
    public void OnTriggerEnter(Collider other)
    {
        if (player_move.mode == 'f')
        {
            player_move.flytime = 0;

            if (player_move.fastfly == true)
            {
                if (player_move.flytime > 5)
                {
                    player_move.mode = 'w';
                    player_move.canfly = 10;
                    stat.health -= 15;

                }
                else if (player_move.flytime > 3)
                {
                    player_move.mode = 'w';
                    player_move.canfly = 5;
                }
                else
                {
                    player_move.mode = 'w';
                }
            }
        }

        if (player_move.mode == 'g')
        {
            player_move.mode = 'w';

           
        }
    }
}
