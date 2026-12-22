using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MM_Manager : MonoBehaviour
{
    [SerializeField] AudioSource _audioSourceClick;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnChangeScene(string _nameScene)
    {
        _audioSourceClick.Play();
        SceneManager.LoadScene(_nameScene);
    }

    public void OnExitApplication()
    {
        _audioSourceClick.Play();
        Application.Quit();
    }
}
