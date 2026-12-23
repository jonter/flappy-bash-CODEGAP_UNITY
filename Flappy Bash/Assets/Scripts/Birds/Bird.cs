using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Bird : MonoBehaviour, IDamagable
{
    [SerializeField] SpriteRenderer myBodySPR;
    public void Grab(float t)
    {
        GetComponent<BirdMovement>().enabled = false;
        transform.DOMoveY(0, t).SetEase(Ease.InQuad).SetDelay(t / 5);
        StartCoroutine(GrabCoroutine(t));
    }

    IEnumerator GrabCoroutine(float t)
    {
        yield return new WaitForSeconds(t / 3);
        GetComponentInChildren<Animator>().speed = 2;
        yield return new WaitForSeconds(t / 3);
        transform.DOScaleY(0.3f, t / 3);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = new Vector3(1, 1, 1);
        GetComponentInChildren<Animator>().speed = 1;
        GetComponent<BirdMovement>().enabled = true;
    }

    public void Kill()
    {
        Color c = myBodySPR.color;
        BirdDeathVFX.Instance.Play(transform.position, c);
        BirdPool.Instance.Return(gameObject);
    }
}

