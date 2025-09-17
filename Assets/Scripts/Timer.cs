using UnityEngine;
using TMPro;
using System;
public class Timer : MonoBehaviour
{
    private TMP_Text timerText;
    enum TimerType { CountUp, CountDown }
    [SerializeField] private TimerType timerType = TimerType.CountUp;
    [SerializeField] private float timeToDisplay = 60f;

    private bool _isRunning = false;

    private void Awake()
    {
        timerText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        EventManager.TimerStart += EventManagerOnTimerStart; 
        EventManager.TimerStop += EventManagerOnTimerStop;
        EventManager.TimerUpdate += EventManagerOnTimerUpdate;
    }

    private void OnDisable()
    {
        EventManager.TimerStart -= EventManagerOnTimerStart; 
        EventManager.TimerStop -= EventManagerOnTimerStop;
        EventManager.TimerUpdate -= EventManagerOnTimerUpdate;
    }

    private void EventManagerOnTimerUpdate(float value) => timeToDisplay += value;

    private void EventManagerOnTimerStart() => _isRunning = true;


    private void EventManagerOnTimerStop() => _isRunning = false;

    private void Update()
    {
        if (!_isRunning) return;
        if (timerType == TimerType.CountDown && timeToDisplay < 0.0f)
        {
            EventManager.OnTimerStop();
            return;
        }
        timeToDisplay += timerType == TimerType.CountDown ? -Time.deltaTime : Time.deltaTime;

        TimeSpan timeSpan = TimeSpan.FromSeconds(timeToDisplay);
        timerText.text = timeSpan.ToString(@"mm\:ss\:ff");
    }
}
   
  
