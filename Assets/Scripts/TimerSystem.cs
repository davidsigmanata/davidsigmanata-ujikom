using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimerSystem : MonoBehaviour
{
    [SerializeField] float _timer = 60f;
    [SerializeField] TextMeshProUGUI _txtTimer;
    [SerializeField] GameObject _panelGameOver;
    [SerializeField] AudioSource _audioSourceGameOver;
    [SerializeField] AudioSource _audioSourceBGM;
    void Start()
    {
        _panelGameOver.SetActive(false);
        _txtTimer.text = "TIMER: " + _timer.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        _timer -= Time.deltaTime;
        float _timerToText = Mathf.Round(_timer);
        _txtTimer.text = "TIMER: " + _timerToText.ToString();

        if (_timer <= 0f)
        {
            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        Time.timeScale = 0f;
        _audioSourceBGM.Stop();
        _audioSourceGameOver.Play();
        _panelGameOver.SetActive(true);
    }
}
