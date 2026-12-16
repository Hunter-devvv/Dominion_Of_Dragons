using UnityEngine;

public class Data_save : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool camera_y_axis_invert;

    public string player_name="bob";

    [Header("0=easy 1=normal 2=chalenge")]
    public int dificulty = 1;

    private void Awake()
    {
        camera_y_axis_invert = false;
        player_name = "bobert esquire the 3ed";
        dificulty = 1;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        gameObject.name = "Data Save";
    }
}
