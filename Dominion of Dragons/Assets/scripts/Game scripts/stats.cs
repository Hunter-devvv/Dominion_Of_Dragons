using UnityEngine;
using UnityEngine.SceneManagement;

public class stats : MonoBehaviour
{
    public float health_max=100;
    public float health=100;

    public int skill_points = 0;

    public float stanima_breath = 100;
    public float stanima_breath_max = 100;

    public int fire_breath_level=0;
    public int ice_breath_level = 0;

    public int lightning_breath_level = 0;

    public GameObject data_object;
    public Data_save data_script;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        data_object = GameObject.Find("Data save");
        data_script = data_object.GetComponent<Data_save>();
        stanima_breath = stanima_breath_max;
        health = health_max;
        skill_points = 0;
        fire_breath_level = 1;
        ice_breath_level = 0;
        lightning_breath_level = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene("game");
        }
    }
}
