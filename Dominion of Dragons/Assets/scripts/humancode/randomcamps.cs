using Unity.VisualScripting;
using UnityEngine;

public class randomcamps : MonoBehaviour
{
    public GameObject camp;
    public GameObject Adultobj;
    public float campX = 0.00f;
    public float campZ = 0.00f;
    public float campY = 0.00f;
    float Randomcampx = 0.00f;
    float randomcampY = 0.00f;
    public float limitXmin = -7.1f;
    public float limitXmax = 450f;
    public float limitzmin = -206f;
    public float limitzmax = 254f;
    public int camps = 0;
    public int campslimit = 5;
    [Header("area")]
    public float areahight = 2;

    void FixedUpdate()
    {
        while (camps <= campslimit)
        {
            if (camp == null || Adultobj == null)
            {
                return;
            }
            randomcampY = Random.Range(limitzmin, limitzmax);
            Randomcampx = Random.Range(limitXmin, limitXmax);
            Vector3 spawnPos = new(Randomcampx, areahight, randomcampY);
            var campsspawn = Instantiate(camp, spawnPos, Quaternion.identity);
            campsspawn.transform.transform.parent = Adultobj.transform;
            camps ++;
        }

    }
}
