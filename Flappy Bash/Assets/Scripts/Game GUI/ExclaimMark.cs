using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ExclaimMark : MonoBehaviour
{
    float scaleX;
    [SerializeField] float animTime = 0.3f;
    AudioSource audio;

    private void OnEnable()
    {
        audio = GetComponent<AudioSource>();
        scaleX = transform.localScale.x;
    }

    private void OnDisable()
    {
        transform.DOKill();
    }

    public void Show(Vector3 pos)
    {
        transform.position = pos;
        transform.DOKill();
        transform.localScale = new Vector3();
        transform.DOScale(scaleX, animTime);

        float rand = Random.Range(20, 30);
        transform.rotation = Quaternion.Euler(0, 0, rand);
        Vector3 rot = new Vector3(0, 0, -rand);
        transform.DORotate(rot, animTime / 4).SetLoops(8, LoopType.Yoyo);

        audio.Play();
        transform.DOScale(0, animTime).SetDelay(animTime * 2);
    }

}
