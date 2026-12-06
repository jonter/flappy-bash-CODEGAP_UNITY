using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Bone : MonoBehaviour
{
    [SerializeField] float lifetime = 30;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.velocity = Random.insideUnitCircle * 5;
        rb.angularVelocity = Random.Range(-1000f, 1000f);
        yield return new WaitForSeconds(lifetime);
        transform.DOScale(0, 1);
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        transform.DOKill();
    }


}
