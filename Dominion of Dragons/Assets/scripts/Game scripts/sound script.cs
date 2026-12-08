using UnityEngine;

public class soundscript : MonoBehaviour
{
    public Movement player;
    public player_collide colide;

    public AudioClip flap;
    public AudioClip walk;

    public AudioSource sound;

    // Update is called once per frame
    void Update()
    {
        if (player.mode == 'w' && (player.side != 0 || player.forward != 0) && colide.collideing>0)
        {
            if (sound.clip != walk || sound.isPlaying == false)
            {
                sound.Stop();
                sound.clip = walk;
                sound.loop = true;
                sound.Play();

            }
        }
         else if (player.mode == 'f')
        {
            if (sound.clip != flap || sound.isPlaying==false)
            {
                sound.Stop();
                sound.clip = flap;
                sound.loop = true;
                sound.Play();

            }
        }
        else
        {
            sound.Stop();
        }
    }
}
