using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemyMovement : MonoBehaviour
{
    float curTime = 0f;
    [SerializeField] float _speed = 300f;
    
    public static event Action OnChangeScoreAdd;
    public static event Action OnChangeScoreSub;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * _speed * Time.deltaTime * 0.02f * -1;
    }

    void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag("Food"))
        {
            Destroy (_other.gameObject);
            Destroy (gameObject);
            
            OnChangeScoreAdd?.Invoke();
        }

        if (_other.CompareTag("FinishEnd"))
        {
            Destroy (gameObject);
            OnChangeScoreSub?.Invoke();
        }
    }
}
