using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodMovement : MonoBehaviour
{
    float curTime = 0f;
    [SerializeField] float _speed = 300f;
    [SerializeField] float _timeDestroy = 3f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (curTime < _timeDestroy)
        {
            transform.position += transform.forward * _speed * Time.deltaTime * 0.02f;
            curTime += Time.deltaTime;
        }
        else {
            Destroy (gameObject);
        }
        
    }
}
