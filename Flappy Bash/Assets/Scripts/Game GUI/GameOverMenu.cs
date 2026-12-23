using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    RectTransform rect;
    [SerializeField] float animTime = 1.5f;

    [SerializeField] Button menuButton;
    [SerializeField] Button restartButton;
    private void OnEnable()
    {
        rect = GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(0, 1800);
        GameState.Instance.OnGameOver += Show;

        menuButton.onClick.AddListener(GoMenu);
        restartButton.onClick.AddListener(RestartLevel);
    }

    private void OnDisable()
    {
        GameState.Instance.OnGameOver -= Show;
        rect.DOKill();
    }

    void Show()
    {
        rect.DOAnchorPosY(0, animTime).SetEase(Ease.OutBounce).SetDelay(2);
    }

    void GoMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    void RestartLevel()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index);
    }

}
