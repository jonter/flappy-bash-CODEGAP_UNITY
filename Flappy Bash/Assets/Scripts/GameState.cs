using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameState : MonoBehaviour
{
    int hp;
    int maxHp;
    bool gameOver = false;
    public event Action OnGameOver;
    HeartDisplay heartDis;
    ExclaimMark mark;

    public static GameState Instance;

    private void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        mark = FindAnyObjectByType<ExclaimMark>();
        heartDis = FindAnyObjectByType<HeartDisplay>();
        Pipe p = FindAnyObjectByType<Pipe>();
        maxHp = p.hp;
        hp = maxHp;
    }

    public void DecreaseHp(Vector3 pos)
    {
        if (gameOver == true) return;
        hp -= 1;
        heartDis.Display(hp);
        ShowExclaim(pos);
        if(hp <= 0)
        {
            gameOver = true;
            if (OnGameOver != null) OnGameOver();
            print("Конец игры");
        }
    }

    void ShowExclaim(Vector3 pos)
    {
        float x = Mathf.Clamp(pos.x, -2, 2);
        pos.x = x;
        mark.Show(pos);
    }

  
}
