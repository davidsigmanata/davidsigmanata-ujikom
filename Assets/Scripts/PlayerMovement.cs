using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float _speed = 350;
    [SerializeField] GameObject _foodPrefab;
    [SerializeField] AudioSource _audioSourceShoot;
    [SerializeField] Animator _animator;

    int _anim_GameOver;

    public static event Action OnShowPausePanel;
    // Start is called before the first frame update
    void Start()
    {
        _anim_GameOver = Animator.StringToHash("Base Layer.GameOver");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.right * _speed * -1 * Time.deltaTime * 0.02f);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * _speed * 1 * Time.deltaTime * 0.02f);
        }

        if (Input.GetMouseButtonDown(0))
        {
            GameObject __instantiateObj = Instantiate(_foodPrefab, transform.position, transform.rotation);
            _audioSourceShoot.Stop();
            _audioSourceShoot.Play();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnShowPausePanel?.Invoke();
        }
    }

    public void PlayAnimation(string _animation)
    {
        Debug.Log(
            "play anim"
        );
        _animator.Play(_anim_GameOver, 0 , 0f);
    }
}
