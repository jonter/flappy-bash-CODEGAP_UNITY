using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinsCounter : MonoBehaviour
{
    private void OnEnable()
    {
        GameState.Instance.OnGameOver += Count;
    }

    private void OnDisable()
    {
        GameState.Instance.OnGameOver -= Count;
    }

    void Count()
    {
        ScoreService ss = FindAnyObjectByType<ScoreService>();
        int score = ss.GetScore();
        int coins = score * 2;
        SaveCoins(coins);
        DisplayCoins(coins);
    }

    void SaveCoins(int coins)
    {
        int all = PlayerPrefs.GetInt("coins");
        PlayerPrefs.SetInt("coins", all + coins);
    }

    void DisplayCoins(int coins)
    {
        TMP_Text mytext = GetComponentInChildren<TMP_Text>();
        mytext.text = "" + coins;
    }


}
