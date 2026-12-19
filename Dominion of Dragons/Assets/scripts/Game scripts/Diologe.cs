using System.Collections;
using TMPro;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;

public class Diologe : MonoBehaviour
{

    [Header("assighned vareables")]
    public TextMeshProUGUI diologe_text;

    public TextMeshProUGUI name_text;
    public TextMeshProUGUI option1;

    public TextMeshProUGUI option2;

    public TextMeshProUGUI optionA;

    public TextMeshProUGUI optionB;

    public TextMeshProUGUI optionC;

    public TextMeshProUGUI next;


    public GameObject diologe_gui;
    public GameObject options_2;
    public GameObject options_3;

    public GameObject single_option;

    public Movement player_Movement;

    public PlayerInput controler_input;
    private CONTROLLER input2;

    [Header("debugging vareables")]

    public float id;

    public bool close_on_click = false;

    public bool Finished_diologe=false;

    public bool Talking = false;

    [Header("0=not ansered 1=option 1  2=option 2")]

    public int anser;

    int numb_of_responce_options = 0;

    string next_text_1="";

    string next_text_2 = "";

    string next_text_3 = "";



    //---------------------------------------------------------------
    //   * works like / normaly dose.
    //---------------------------------------------------------------
    //  *<   slow down text type
    //  *>   speed up text type
    //  *_   pause for 1 second=
    //  *]   wait for mouse click, clear the text, and then continue
    //---------------------------------------------------------------

    IEnumerator slowtext(string text_speak, float type_delay, bool talk_end)
    {
        float true_type_delay = type_delay;
        bool speshal_character = false;
        bool clear = false;
        float bonus_wait = 0;
        for (int i = 0;  i < text_speak.Length; i++)
        {
            bonus_wait = 0;
            clear = false;

            if (speshal_character == true)
            {
                speshal_character = false;
                switch (text_speak[i])
                {
                    case '*':
                        diologe_text.text = diologe_text.text + '*';
                    break;

                    case ']':
                        clear = true;

                        bool has_clicked = false;

                        while(has_clicked==false)
                        {

                            if (input2.Player.basic_attack.triggered == true || Input.GetMouseButtonDown(0))
                            {
                                has_clicked = true;
                            }

                            yield return null;
                        }
                        
                    break;

                    case '>':
                        true_type_delay *= 2f;

                    break;

                    case '<':
                        true_type_delay *= 0.5f;
                    break;

                    case '_':
                        bonus_wait = 1;
                     break;

                    default:
                        diologe_text.text = diologe_text.text + text_speak[i];

                    break;

                }
            }
            else
            {
                if (text_speak[i] == '*')
                {
                    
                    speshal_character = true;

                }
                else
                {
                    diologe_text.text = diologe_text.text + text_speak[i];
                }
            }

            if (clear == true)
            {
                diologe_text.text = "";
            }
          

            yield return new WaitForSeconds(true_type_delay+bonus_wait);



        }


        Finished_diologe = true;

        if (talk_end == true)
        {
            Talking = false;

        }
        else
        {
            Talking = true;
            diologe_gui.SetActive(false);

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

    public void overhear(string NAME, string TXT, float duration  )
    {
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

        name_text.text = NAME;
        diologe_text.text = "";
        diologe_gui.SetActive(true);
        StartCoroutine(slowtext_overhear(TXT,0.05f, duration));

    }

    public void converstaion_1_option(string NAME, string TXT_Before_options, string TXT_After_options, string Option_text)
    {
        Talking = true;
        anser = 0;
        Finished_diologe = false;

        name_text.text = NAME;
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

        next_text_1 = TXT_After_options;

        next.text = Option_text;

        numb_of_responce_options = 1;

        diologe_gui.SetActive(true);
        StartCoroutine(slowtext(TXT_Before_options,0.05f,false));


    }

    public void converstaion_2_options(string NAME, string TXT_Before_options, string TXT_After_options_1, string TXT_After_options_2, string Option_text_1, string Option_text_2)
    {
        Talking = true;

        anser = 0;
        Finished_diologe = false;

        name_text.text = NAME;
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);
        
        next_text_1 = TXT_After_options_1;
        next_text_2 = TXT_After_options_2;


        option1.text = Option_text_1;
        option1.text = Option_text_2;



        numb_of_responce_options = 2;

        diologe_gui.SetActive(true);
        StartCoroutine(slowtext(TXT_Before_options, 0.05f, false));
    }
    public void converstaion_3_options(string NAME, string TXT_Before_options, string TXT_After_options_1, string TXT_After_options_2, string TXT_After_options_3 , string Option_text_1, string Option_text_2, string Option_text_3)
    {
        Talking = true;
        anser = 0;
        Finished_diologe = false;

        name_text.text = NAME;
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

        next_text_1 = TXT_After_options_1;
        next_text_2 = TXT_After_options_2;
        next_text_3 = TXT_After_options_3;


        optionA.text = Option_text_1;
        optionB.text = Option_text_2;
        optionC.text = Option_text_3;


        numb_of_responce_options = 3;

        diologe_gui.SetActive(true);
        StartCoroutine(slowtext(TXT_Before_options, 0.05f, false));

    }

    public void Press_button_1()
    {

    }
    public void Press_button_2()
    {



    }
    public void Press_button_3()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Talking = false;
        numb_of_responce_options = 0;

        next_text_1 = "";
        next_text_2 = "";
        next_text_3 = "";

        Finished_diologe = false;
        input2 = player_Movement.input2;
        diologe_gui.SetActive(false);
        close_on_click = false;
        anser = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
