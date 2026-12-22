using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float _speed = 350;
    [SerializeField] GameObject _food;
    // Start is called before the first frame update
    void Start()
    {
        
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
            GameObject __instantiateObj = Instantiate(_food, transform.position, transform.rotation);
        }
    }
}
