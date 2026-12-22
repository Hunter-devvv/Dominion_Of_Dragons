using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class Menuscript : MonoBehaviour
{
    public GameObject Ob_Settings;

    public GameObject Ob_Credits;

    public TMP_Dropdown quality;
    public Toggle full;
    public GameObject buttons;

    public GameObject Start_menu;

    public Image easy;
    public Image normal;
    public Image chalenge;
    public Toggle invert_y;

    public Data_save data_script;

    public TextMeshProUGUI dificulty_description;

    public TextMeshProUGUI name_enter;
    public float mouse_x = 0;
    public float mouse_y = 0;

    public float h_hight = 0;
    public float h_width = 0;


    public Vector2 mouse_relitive = new Vector2(0, 0);

    public AudioSource click;

    void Start()
    {
        full.isOn = false;

        Ob_Credits.SetActive(false);
        Ob_Settings.SetActive(false);
        Start_menu.SetActive(false);

    }

    public void Resolution_change()
    {
        QualitySettings.SetQualityLevel(quality.value,true);
    }

    public void fullscreen()
    {
        if (full.isOn==true)
        {
            Screen.fullScreen = true;
        }
        else
        {
            Screen.fullScreen = false;

        }
    }


    public void Play()
    {

        Start_menu.SetActive(true);
        buttons.SetActive(false);

        easy.color = Color.white;
        normal.color = Color.green;
        chalenge.color = Color.white;
    }

    private void Update()
    {
        data_script.camera_y_axis_invert = invert_y.isOn;
      

        switch (data_script.dificulty)
        {
            case 0:
                dificulty_description.text = "+20% Health     +20% Breath Stanima    \nno fall dammage";
                break;
            case 1:
                dificulty_description.text = "no gameplay changes";

                break;
            case 2:
                dificulty_description.text = "-20% Health     -20% Breath Stanima    \nflying at low stanima deals dammage";

                break;
        }
    }

    public void change_name()
    {
        data_script.player_name = name_enter.text;

    }
    public void start_game()
    {

        SceneManager.LoadScene("game");
        
    }

    public void easy_dificulty()
    {
        data_script.dificulty = 0;

        easy.color = Color.green;
        normal.color = Color.white;
        chalenge.color = Color.white;

    }

    public void normal_dificulty()
    {
        data_script.dificulty = 1;

        easy.color = Color.white;
        normal.color = Color.green;
        chalenge.color = Color.white;

    }

    public void hard_dificulty()
    {
        data_script.dificulty = 2;

        easy.color = Color.white;
        normal.color = Color.white;
        chalenge.color = Color.green;

    }

    public void Exit()
    {
        Application.Quit();
    }

    public void CloseGUI()
    {
        Ob_Credits.SetActive(false);
        Ob_Settings.SetActive(false);
        

    }

    public void Setting()
    {
        Ob_Credits.SetActive(false);
        Ob_Settings.SetActive(true);

    }

    public void Credits()
    {
        Ob_Credits.SetActive(true);
        Ob_Settings.SetActive(false);
    }

}
