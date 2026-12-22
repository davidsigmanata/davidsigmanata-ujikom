using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    float _curTimer;
    [SerializeField] GameObject[] _enemyPrefab;
    [SerializeField] float _spawnTimer = 2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_curTimer > _spawnTimer)
        {
            SpawnEnemy();
            _curTimer = 0f;
        }
        _curTimer += Time.deltaTime;
    }

    void SpawnEnemy()
    {
        int _spawnType = Random.Range(0, _enemyPrefab.Length);
        float pos_z = 8f;
        float pos_x = Random.Range(-10f, 10f);
        Vector3 _position = new Vector3(pos_x, 0f, pos_z);
        GameObject _instantiateEnemy = Instantiate(_enemyPrefab[_spawnType], _position, Quaternion.identity);
    }
}
