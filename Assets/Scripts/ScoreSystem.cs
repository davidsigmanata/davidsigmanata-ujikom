using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    private int _score;
    [SerializeField] TextMeshProUGUI _text_score;
    [SerializeField] int _addScore = 1;
    [SerializeField] int _subScore = -3;
    [SerializeField] AudioSource _audioSourceEnemyDestroyed;

    
    // Start is called before the first frame update
    void Start()
    {
        _text_score.text = "SCORE: 0";
    }

    void OnEnable()
    {
        EnemyMovement.OnChangeScoreAdd += AddScore;
        EnemyMovement.OnChangeScoreSub += SubScore;
    }

    void OnDisable()
    {
        EnemyMovement.OnChangeScoreAdd -= AddScore;
        EnemyMovement.OnChangeScoreSub -= SubScore;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore()
    {
        _score += _addScore;
        _audioSourceEnemyDestroyed.Play();
        _text_score.text = "SCORE: " + _score.ToString();
    }

    public void SubScore()
    {
        _score += _subScore;
        _text_score.text = "SCORE: " + _score.ToString();
    }
}

