using System.Collections;
using System.Runtime.InteropServices.ComTypes;
using TMPro;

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

    public GUISCRIPT gui_script;

    public GameObject diologe_gui;
    public GameObject options_2;
    public GameObject options_3;

    public GameObject single_option;

    public Movement player_Movement;

    public stats Player_stats;
    public PlayerInput controler_input;
    private CONTROLLER input2;
    public GameObject data_object;

    public Data_save data_script;

    public Animation Hatch;
    public Animator Hatch2;

    public GameObject EGG;

    public GameObject Steal_key;

    [Header("debugging vareables")]

    public float id;

    public bool close_on_click = false;

    public bool Finished_diologe=false;

    public bool Talking = false;

    public int Stored_anser = 0;


    [Header("0=not ansered 1=option 1  2=option 2")]

    public int anser;

    int numb_of_responce_options = 0;

    public string next_text_1="";

    public string next_text_2 = "";

    public string next_text_3 = "";

    public string name_1 = "";
    public string name_2 = "";
    public string name_3 = "";
    public string name_4 = "";

    

    public string player_name = "Bob";

    [Header("editable vareables")]

    public float delay = 0.05f;


    //---------------------------------------------------------------
    //   * works like / normaly dose.
    //---------------------------------------------------------------
    //  *<   slow down text type
    //  *>   speed up text type
    //  *_   pause for 1 second
    //  *-   pause for 0.3 seconds
    //  *]   wait for mouse click, clear the text, and then continue
    //  *1   set name to name1
    //  *2   set name to name2
    //  *3   set name to name3
    //  *4   set name to name4
    //  *A   Store anser (player chose option 1)
    //  *B   Store anser (player chose option 2)
    //  *C   Store anser (player chose option 3)
    //  *!   player hatch
    //---------------------------------------------------------------

    IEnumerator LOOK()
    {
        for (int i = 0; i < 10; i++)
        {
            yield return null;
            data_object = GameObject.Find("Data Save");

            if (data_object)
            {
                data_script = data_object.GetComponent<Data_save>();

                player_name = data_script.player_name;
            }


        }


    }
    IEnumerator Hatch_start()
    {
        Hatch2.enabled = true;
        Hatch.Play();
        yield return new WaitForSeconds(3f);
        EGG.SetActive(false);
    }
    IEnumerator slowtext(string text_speak, bool talk_end)
    {
        diologe_text.text = "";
        float true_type_delay = delay;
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
                        true_type_delay *= 0.5f;

                    break;

                    case '<':
                        true_type_delay *= 2f;
                    break;

                    case '_':
                        bonus_wait = 1;
                     break;

                    case '-':
                        bonus_wait = 0.3f;
                        break;

                    case '1':
                        name_text.text = name_1;
                        break;

                    case '2':
                        name_text.text = name_2;
                        break;

                    case '3':
                        name_text.text = name_3;
                        break;

                    case '4':
                        name_text.text = name_4;
                        break;

                    case 'A':
                        Stored_anser = 1;

                        break;
                    case 'B':
                        Stored_anser = 2;

                        break;
                    case 'C':
                        Stored_anser = 3;

                        break;
                    case '!':
                        StartCoroutine(Hatch_start());
                        

                        break;
                    case 'E':
                        Steal_key.SetActive(true);
                        gui_script.controls_shown = true;
                        diologe_gui.SetActive(false);

                        bool has_clicked2 = false;

                        while (has_clicked2 == false)
                        {

                            if (input2.Player.Move.triggered == true || Input.GetKeyDown(KeyCode.S))
                            {
                                has_clicked2 = true;
                            }

                            yield return null;
                        }
                        Steal_key.SetActive(false);

                        Player_stats.Hached = true;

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
          

            if (input2.Player.basic_attack.IsInProgress() || Input.GetMouseButton(0))
            {
                yield return new WaitForSeconds((true_type_delay + bonus_wait)/4);

            }
            else
            {
                yield return new WaitForSeconds(true_type_delay + bonus_wait);

            }




        }



        if (talk_end == true)
        {
            Talking = false;
            diologe_gui.SetActive(false);
            Finished_diologe = false;

        }
        else
        {
            Talking = true;
            Finished_diologe = true;


        }
    }

    IEnumerator slowtext_overhear(string text_speak, float delay2, Vector3 origin, float maxdistance)
    {
        id++;
        float curentId = id;
        Vector3 player_pos = player_Movement.player.position;
        float true_type_delay = delay;
        bool speshal_character = false;
        float bonus_wait = 0;

        for (int i = 0; i < text_speak.Length; i++)
        {
            bonus_wait = 0;
            if (curentId != id)
            {
                diologe_text.text = "";

                break;
            }
            if (speshal_character == true)
            {
                speshal_character = false;
                switch (text_speak[i])
                {
                    case '*':
                        diologe_text.text = diologe_text.text + '*';
                        break;
                    case '>':
                        true_type_delay *= 0.5f;

                        break;

                    case '<':
                        true_type_delay *= 2f;
                        break;

                    case '_':
                        bonus_wait = 1;
                        break;

                    case '-':
                        bonus_wait = 0.3f;
                        break;
                   
                    default:
                        diologe_text.text = diologe_text.text + text_speak[i];

                        break;

                }
            }
            else
            {
                Vector3 distance = new Vector3(Mathf.Abs(player_pos.x - origin.x), Mathf.Abs(player_pos.y - origin.y), Mathf.Abs(player_pos.z - origin.z));

                float total_distance = distance.magnitude;

                if (total_distance < maxdistance)
                {
                    if (text_speak[i] == '*')
                    {

                        speshal_character = true;

                    }
                    else
                    {
                        diologe_gui.SetActive(true);
                        diologe_text.text = diologe_text.text + text_speak[i];
                    }
                       

                }
                else
                {
                    diologe_text.text = "";
                    break;

                }

            }

            yield return new WaitForSeconds(true_type_delay+bonus_wait);

        }
        yield return new WaitForSeconds(delay2);
        diologe_text.text = "";

        diologe_gui.SetActive(false);

    }

    public void set_2_names(string N1,string N2)
    {
        name_1 = N1;
        name_2 = N2;
    }

    public void set_3_names(string N1, string N2, string N3)
    {
        name_1 = N1;
        name_2 = N2;
        name_3 = N3;

    }

    public void set_4_names(string N1, string N2, string N3, string N4)
    {
        name_1 = N1;
        name_2 = N2;
        name_3 = N3;
        name_4 = N4;
    }

    public void overhear(string NAME, string TXT, float duration, Vector3 origin, float maxdistance)
    {
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

        name_text.text = NAME;
        diologe_text.text = "";
        diologe_gui.SetActive(true);
        StartCoroutine(slowtext_overhear(TXT, duration,origin,maxdistance));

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
        StartCoroutine(slowtext(TXT_Before_options,false));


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
        StartCoroutine(slowtext(TXT_Before_options, false));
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
        StartCoroutine(slowtext(TXT_Before_options, false));

    }

    public void Press_button_1()
    {
        anser = 1;
       
        StartCoroutine(slowtext(next_text_1, true));
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);
    }
    public void Press_button_2()
    {

        anser = 2;

        StartCoroutine(slowtext(next_text_2, true));
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

    }
    public void Press_button_3()
    {
        anser = 3;

        StartCoroutine(slowtext(next_text_3, true));
        options_2.SetActive(false);
        options_3.SetActive(false);
        single_option.SetActive(false);

    }

    IEnumerator start_into_diologe()
    {
        yield return null;
        yield return null;
        yield return null;
        set_4_names("one-eyed guard", "fat guard", "scientist", "both guards");


        converstaion_3_options("scientist", "" +
              "*<Finally*>,*- I was beginning to wonder if you two would ever come back! *]" +
              "You do have the egg,*- right?*]" +
              "*2 Of course we got the egg!*- that was the whole reason we left, *- IDIOT! *]" +
              "*3 Hmmmm*<...*-*> good to see that you remembered that this time. *]" +
              "*2 *< WHAT?*-*> did you think we would fail or something?*]" +
              "*1 I would *<NEVER*> fail the wizard *]" +
              "*3 Oh, NEVERMIND,*- let me just put the egg in the cage where it belongs *]" +
              "if The wizards theory is correct,*- this should give us *<immense*>*> power!*< *] " +
              "*1 I will say,*- I expected a whole lot more fighting on this mission*]" +
              "*2 I agree,*- it feels odd to me that his dad would just give him to us so willingly *]" +
              "*1 Perhaps it would be strange for a human,*- but it makes *>perfect sense for a dragon*<*]" +
              "*< Dragons*> are *<selfish*> by nature, *-any dragon would give up his son up for themselves if they had the chance*]" +
              "*3 I am in complete agreement with this statement,*- the dragon kingdom would benefit greatly from being ruled by our glorious wizard! *] " +
              "He will be more just and powerful than that coward of a king could ever dream of being!*]" +
              "*1*!The egg is cracking!*- everyone, *>shut your mouths*<*] *!" +
              "*1 well lookie hear,*- " + player_name + " finally joined us.*_ How are you doing,*- you ugly lizard? *]" +
              "*2 Are you serious?,*- his name is " + player_name + "?*_ thats the stupidest name ive ever heard!",

              "*2 How pitiful,*- you think your family cares about you? *] you father is the reason you're here in the first place!*_ nobody is coming to get you.*] just face it, you'll *<NEVER*> escape*]*E",
              "*2 Oh look!*- The lizard can talk!*_ Too bad he has a big mouth.*]*1 we won't tell you anything,*- you're our test subject and nothing more! *]*E",
              "*4 Hahhahahahhahahahhhahhaa *]" +
              "*2 You think you're tough or cool or something?*] my grandma could yell louder than that! *]*E",

              "Shut up! my family will save me and beat you up!",
              "Where am I? Why'd you put me here!",
              "*Roar at them as loud as possible*"


            );

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Steal_key.SetActive(false);
        Hatch2.enabled = false;

        StartCoroutine(LOOK());
        Stored_anser = 0;
        id = 0;
        Talking = false;
        numb_of_responce_options = 0;

        next_text_1 = "";
        next_text_2 = "";
        next_text_3 = "";

        name_1 = "";
        name_2 = "";
        name_3 = "";
        name_4 = "";

        Finished_diologe = false;
        input2 = player_Movement.input2;
        diologe_gui.SetActive(false);
        close_on_click = false;
        anser = 0;
        EGG.SetActive(true);

        //---------------------------------------------------------------
        //   * works like / normaly dose.
        //---------------------------------------------------------------
        //  *<   slow down text type
        //  *>   speed up text type
        //  *_   pause for 1 second
        //  *-   pause for 0.3 seconds
        //  *]   wait for mouse click, clear the text, and then continue
        //  *1   set name to name1
        //  *2   set name to name2
        //  *3   set name to name3
        //  *4   set name to name4
        //  *A   Store anser (player chose option 1)
        //  *B   Store anser (player chose option 2)
        //  *C   Store anser (player chose option 3)
        //  *!   player hatch
        //---------------------------------------------------------------




        StartCoroutine(start_into_diologe());







         // set_2_names("Hunter", "defenetly not hunter");

        // converstaion_3_options(
        //"Hunter",

        //"Hey this is hunter, just testing to see if this works *] " +
        //"*> this text should be fast *] " +
        //"*<*< and this text should be slow *]" +
        //" *> hear i should pause...*_before resumeing typing *]" +
        //" *2 hi this is um*<*<...*_*> bob,*-*> yes, bob, just testing to make shure multiple people can speak*]" +

        //"*1 sellect a number to see what happens",

        //"you selected option 1 *] " +
        //"and thats the diolge system so far! (yes i still remeber you pressed option 1) *]",

        //"you selected option 2 *] " +
        //"and thats the diolge system so far! (yes i still remeber you pressed option 2) *]",

        //"you sellected option 3 *] " +
        //"and thats the diolge system so far! (yes i still remeber you pressed option 3) *]", 

        //"option 1",
        //"option 2",
        //"option 3"
        //); 



    }

    // Update is called once per frame
    void Update()
    {
        if (Talking == true && Finished_diologe == true)
        {
            Finished_diologe = false;

            switch (numb_of_responce_options)
            {
                case 1:
                    options_2.SetActive(false);
                    options_3.SetActive(false);
                    single_option.SetActive(true);

                    break;

                case 2:
                    options_2.SetActive(true);
                    options_3.SetActive(false);
                    single_option.SetActive(false);

                    break;

                case 3:
                    options_2.SetActive(false);
                    options_3.SetActive(true);
                    single_option.SetActive(false);

                    break;
            }
        }
    }
}
