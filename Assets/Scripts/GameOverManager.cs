using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] GameObject _panelGameOver;
    [SerializeField] AudioSource _audioSourceGameOver;
    [SerializeField] AudioSource _audioSourceBGM;
    [SerializeField] AudioSource _audioSourceClick;

    void OnEnable()
    {
        TimerSystem.OnGameOver += ShowGameOver;
    }

    void OnDisable()
    {
        TimerSystem.OnGameOver -= ShowGameOver;
    }
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        _panelGameOver.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ShowGameOver()
    {
        Time.timeScale = 0f;
        _audioSourceBGM.Stop();
        _audioSourceGameOver.Play();
        _panelGameOver.SetActive(true);
    }

    public void OnChangeScene(string _nameScene)
    {
        SceneManager.LoadScene(_nameScene);
        _audioSourceClick.Play();
    }
}
