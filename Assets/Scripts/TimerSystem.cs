using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class TimerSystem : MonoBehaviour
{
    [SerializeField] GameObject _cameraOne;
    [SerializeField] GameObject _cameraTwo;
    [SerializeField] float _timer = 60f;
    [SerializeField] TextMeshProUGUI _txtTimer;
    [SerializeField] PlayerMovement _player;
    bool _isGameOver = false;

    public static event Action OnGameOver;
    void Start()
    {
        _txtTimer.text = "TIMER: " + _timer.ToString();
        _cameraOne.SetActive(true);
        _cameraTwo.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        _timer -= Time.deltaTime;
        float _timerToText = Mathf.Round(_timer);
        _txtTimer.text = "TIMER: " + _timerToText.ToString();

        if (_timer <= 0f)
        {
            if (!_isGameOver)
            {
                _isGameOver = true;
                _cameraOne.SetActive(false);
                _cameraTwo.SetActive(true);
                OnGameOver?.Invoke();
                _player.PlayAnimation("GameOver");
            }
        }
    }
}
