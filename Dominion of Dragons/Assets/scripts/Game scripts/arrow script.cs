using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;
using static UnityEngine.Rendering.DebugUI;

public class arrowscript : MonoBehaviour
{
    [Header("asighned vareables")]

    public stats player_stats;
    public Movement player_movement;
    private Rigidbody Arrow;

    [Header("editable vareables")]
    public float damage = 5f;

    public bool is_net = false;


    void Start()
    {
        Arrow = gameObject.GetComponent<Rigidbody>();

    }

    // Update is called once per frame
   

    private void OnTriggerEnter(Collider hit)
    {
        if (gameObject.name == "arrow")
        {
            if (hit.gameObject.CompareTag("Player"))
            {
                
                if (is_net == false)
                {
                    switch (hit.gameObject.name)
                    {


                        case "hitbox head":

                            player_stats.health -= damage * 2;
                            Destroy(gameObject);
                            break;

                        case "hitbox body":

                            player_stats.health -= damage;
                            Destroy(gameObject);

                            break;

                        case "hitbox wings":

                            player_stats.health -= damage * 0.5f;
                            player_movement.fast_fly = false;
                            player_movement.fly_time = Mathf.Clamp(player_movement.fly_time, 0, 0.5f);

                            if (player_movement.tired >= 1)
                            {
                                player_movement.mode = 'w';
                                player_movement.canfly = 6;


                            }


                            Destroy(gameObject);

                            break;

                        case "hitbox tail":

                            player_stats.health -= damage * 0.3f;
                            Destroy(gameObject);

                            break;


                    }
                }
                else
                {
                    if (hit.gameObject.name.Contains("hitbox"))
                    {
                        if (player_stats.hb
                            )
                    }
                }
            }

        }



    }



}
