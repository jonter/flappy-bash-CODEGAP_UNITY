using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[SelectionBase]
public class BirdMovement : MonoBehaviour
{
    float minY;
    Rigidbody2D rb;
    [SerializeField] float jumpPower = 8;
    [SerializeField] float gravity = 2;
    [SerializeField] float speedX = 2;

    Transform graphics;
    Collider2D col;

    bool backtrack = false;
    float limitX;
    // Start is called before the first frame update
    void Start()
    {
        col = GetComponent<Collider2D>();
        graphics = transform.GetChild(0);
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravity;
        minY = transform.position.y;
        limitX = transform.position.x * -1;
    }

    private void OnDisable()
    {
        rb.gravityScale = 0;
        rb.velocity = new Vector2();
        transform.DOKill();
    }

    // Update is called once per frame
    void Update()
    {
        CheckLeave();
        if (transform.position.y < minY) Jump();
        if(backtrack == false)
        {
            RotateToVelocity();
            CheckPipes();
        }
    }

    void CheckLeave() // проверка птицы, не вылетела ли она за границы
    {
        if(transform.position.x > limitX)
        {
            FindAnyObjectByType<GameState>().DecreaseHp(transform.position);
            Destroy(gameObject);
        }

    }

    void CheckPipes()
    {
        if (backtrack == true) return;
        LayerMask layer = LayerMask.GetMask("Pipes");
        bool isTouch = col.IsTouchingLayers(layer);
        if (isTouch == false) return;

        backtrack = true;
        float rx = -speedX + Random.Range(0f, 0.3f);
        float rj = jumpPower + Random.Range(0f, 1f);

        rb.velocity = new Vector2(rx, rj);
        Vector3 rot = new Vector3(0, 0, Random.Range(360f, 600f));
        float animTime = Random.Range(0.6f, 0.8f);
        transform.DORotate(rot, animTime, RotateMode.LocalAxisAdd);
    }
    
    void Jump()
    {
        float rx = speedX + Random.Range(-0.1f, 0.1f);
        float rj = jumpPower + Random.Range(-1f, 1f);
        backtrack = false;
        rb.velocity = new Vector2(rx, rj);
    }

    void RotateToVelocity()
    {
        Vector3 dir = rb.velocity.normalized;
        dir.y = dir.y / 2;
        graphics.right = dir;
    }

}
