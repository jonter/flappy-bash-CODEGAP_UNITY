using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class ComboText : MonoBehaviour
{
    TMP_Text mytext;
    CrushZone cz;

    [SerializeField] float animTime = 0.2f;

    private void OnEnable()
    {
        mytext = GetComponent<TMP_Text>();
        cz = FindAnyObjectByType<CrushZone>();
        cz.OnSlam += ShowCombo;
        mytext.text = "";
    }

    private void OnDisable()
    {
        cz.OnSlam -= ShowCombo;
        transform.DOKill();
    }

    void ShowCombo(int count)
    {
        if (count < 2) return;

        StartCoroutine(ComboCoroutine(count));
    }

    IEnumerator ComboCoroutine(int count)
    {
        mytext.text = "combo x" + count;
        float t = animTime;
        if (count >= 4)
        {
            t *= 2;
            mytext.text = "COMBO! x" + count;
        }
        transform.DOKill();
        transform.localScale = new Vector3();
        transform.DOScale(1, t).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(t);
        transform.DOScale(0, t);
    }

}
