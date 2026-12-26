using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float time = 30.0f;
    private bool canCountDown = false;
    private void Start()
    {
        
    }

    private void Update()
    {
        if (canCountDown == true)
        {
            time-=Time.deltaTime;
            timerText.text="Time:"+time.ToString("F1");

        }
    }

    public void CountDown(bool countDown)
    {
        this.canCountDown = countDown;
        if(canCountDown == false)
        {
            time = 0;
            timerText.text = "Game over!!!";
        }
    }
}
