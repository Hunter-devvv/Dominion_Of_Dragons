using UnityEngine;

public class Blink : MonoBehaviour
{

    public RectTransform Top;
    public RectTransform bottom;

    public float timer;

    public float max_timer;

    public float start_open1 = 1;
    public float end_open1 = 2;

    public float close2=3;

    public float open2 = 4;
    public float timer2;
    float timer_size;
    public float pos_y;
    public float presentage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Top.gameObject.SetActive(true);
        bottom.gameObject.SetActive(true);

        if (timer < max_timer)
        {
            timer += Time.deltaTime;
        }

        if (timer > open2)
        {
            Top.anchoredPosition = new Vector2(0, 500);
            bottom.anchoredPosition = new Vector2(0, -500);
        }
        else if (timer > close2)
        {
             timer2 = timer - close2;
             timer_size = open2 - close2;
             presentage = timer2 / timer_size;
             pos_y = 500 * presentage;

            Top.anchoredPosition = new Vector2(0, 0 + pos_y);
            bottom.anchoredPosition = new Vector2(0, 0 - pos_y);

        }
        else if (timer > end_open1)
        {
             timer2 = timer - end_open1;
             timer_size = close2 - end_open1;
             presentage = timer2 / timer_size;
             pos_y = 500 * presentage;

            Top.anchoredPosition = new Vector2(0, 500 - pos_y);
            bottom.anchoredPosition = new Vector2(0, (-500) + pos_y);
        }
        else if (timer > start_open1)
        {
             timer2 = timer - start_open1;
             timer_size = end_open1 - start_open1;
             presentage = timer2 / timer_size;
             pos_y = 500 * presentage;

            Top.anchoredPosition = new Vector2(0, 0 + pos_y);
            bottom.anchoredPosition = new Vector2(0, 0 - pos_y);
        }
        else
        {
            Top.anchoredPosition = new Vector2(0, 0);
            bottom.anchoredPosition = new Vector2(0, 0);

        }

    }
}
