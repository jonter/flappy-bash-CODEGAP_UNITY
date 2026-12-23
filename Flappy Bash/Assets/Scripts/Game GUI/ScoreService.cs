using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreService : MonoBehaviour
{
    TMP_Text scoreText;
    int score = 0;
    CrushZone cz;

    public int GetScore() { return score; }
    // Start is called before the first frame update
    void Start()
    {
        cz = FindAnyObjectByType<CrushZone>();
        scoreText = GetComponent<TMP_Text>();
        scoreText.text = "" + score;
        cz.OnSlam += AddScore;
    }

    void AddScore(int count)
    {
        int add = count * count;
        score += add;
        scoreText.text = "" + score;
    }

    
}
