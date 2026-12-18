using System.Collections;
using TMPro;
using UnityEngine;

public class Diologe : MonoBehaviour
{

    [Header("assighned vareables")]
    public TextMeshProUGUI diologe_text;

    public TextMeshProUGUI name_text;
    public TextMeshProUGUI option1;

    public TextMeshProUGUI option2;
    public TextMeshProUGUI next;


    public GameObject diologe_gui;
    public GameObject options;
    public GameObject single_option;

    [Header("debugging vareables")]

    public float id;

    public bool close_on_click = false;

    [Header("0=not ansered 1=option 1  2=option 2")]

    public int anser;

    IEnumerator slowtext(string text_speak, float type_delay)
    {
        for (int i = 0;  i < text_speak.Length; i++)
        {

            diologe_text.text = diologe_text.text + text_speak[i];
            yield return new WaitForSeconds(type_delay);

        }
    }

    IEnumerator slowtext_overhear(string text_speak, float type_delay, float delay2)
    {
        for (int i = 0; i < text_speak.Length; i++)
        {

            diologe_text.text = diologe_text.text + text_speak[i];
            yield return new WaitForSeconds(type_delay);

        }
        yield return new WaitForSeconds(delay2);
        diologe_text.text = "";

        diologe_gui.SetActive(false);

    }

    public void overhear(string TXT, string NAME, float duration)
    {
        options.SetActive(false);
        single_option.SetActive(false);

        diologe_text.text = "";
        diologe_gui.SetActive(true);
        StartCoroutine(slowtext_overhear(TXT,0.05f, duration));

    }

    public void converstaion(string TXT, string NAME, bool multiple_options, float talkdelay, int talk_id, bool exit_after)
    {
        close_on_click = exit_after;
        diologe_text.text = "";
        if (multiple_options == true)
        {
            options.SetActive(true);
            single_option.SetActive(false);

        }
        else
        {

            options.SetActive(false);
            single_option.SetActive(true);
        }

        diologe_gui.SetActive(true);
        StartCoroutine(slowtext(TXT, talkdelay));

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        diologe_gui.SetActive(false);
        close_on_click = false;
        anser = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
