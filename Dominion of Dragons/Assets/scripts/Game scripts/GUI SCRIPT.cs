using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GUISCRIPT : MonoBehaviour
{

    [Header("assighned vareables")]


    public stats player_stats;

    public Movement movement_stats;

    public Slider health_bar;

    public Slider stanima_bar;

    public Slider war_meter;


    public Slider win_meter;

    public Slider stanima_meter;

    public Slider breath_stanima_meter;

    public Button controls_shown_button;

    public GameObject controls_gui;

    public TextMeshProUGUI controls_shown_text;

    public GameObject you_died;
    [Header("viewing/debugging vareables")]

    public Image stanima_fill;

    public bool controls_shown = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controls_shown = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player_stats.dead == true && you_died.activeInHierarchy==false)
        {
            you_died.SetActive(true);

        }
        
        if (movement_stats.tired == 1)
        {
            stanima_fill.color = Color.red;
        }
        else if (movement_stats.tired == 2)
        {
            stanima_fill.color = Color.yellow;

        }
        else
        {
            stanima_fill.color = Color.green;

        }



        if (controls_shown == true)
        {
            controls_gui.SetActive(true);
            controls_shown_text.text = "hide controls";
        }
        else
        {
            controls_gui.SetActive(false);
            controls_shown_text.text = "show controls";

        }

        health_bar.maxValue = player_stats.health_max;
        health_bar.value = player_stats.health;

        stanima_bar.maxValue = movement_stats.MAX_stanima;
        stanima_bar.value = movement_stats.stanima;

        breath_stanima_meter.maxValue = player_stats.stanima_breath_max;
        breath_stanima_meter.value = player_stats.stanima_breath;

    }

    public void show_hide_controls()
    {
        controls_shown = !controls_shown;
    }

    public void give_up()
    {
        Application.Quit();
    }

    public void try_again()
    {
        SceneManager.LoadScene("game");
    }
}
