using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    bool _isPause = false;
    [SerializeField] GameObject _panelPause;
    [SerializeField] AudioSource _audioSourceClick;
    // Start is called before the first frame update
    void Start()
    {
        _panelPause.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        PlayerMovement.OnShowPausePanel += PauseLogic;
    }

    void OnDisable()
    {
        PlayerMovement.OnShowPausePanel -= PauseLogic;
    }

    void PauseLogic()
    {
        Debug.Log("pause?" + _isPause);
        if (_isPause)
        {
            ShowPauseMenu(!_isPause);
            _isPause = false;
        }
        else
        {
            ShowPauseMenu(!_isPause);
            _isPause = true;
        }
    }
    
    void ShowPauseMenu(bool _show)
    {   
        if (_show)
        {
            Time.timeScale = 0f;
            _panelPause.SetActive(true);
        }
        else
        {
            _panelPause.SetActive(false);
            Time.timeScale = 1f;
        }
        
    }

    public void OnClickResume()
    {
        ShowPauseMenu(!_isPause);
        _isPause = false;
        _audioSourceClick.Play();
    }
}
