using System.Collections;
using UnityEngine;

public class SharkScript : MonoBehaviour
{
    [SerializeField] float minSpeed = 75f;
    [SerializeField] float maxSpeed = 125f;
    Animator animator;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    bool isFrozen = false;
    Color baseColor;
    bool hasWaited = false;
    bool goingRight;
    float randomSpeed;
    float waitTime = 6f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        randomSpeed = Random.Range(minSpeed, maxSpeed);
        baseColor = spriteRenderer.color;
        if (transform.position.x < 0)
        {
            rb.AddForce(Vector2.right * randomSpeed);
            goingRight = true;
        }
        else
        {
            rb.AddForce(Vector2.left * randomSpeed);
            goingRight = false;
        }
    }

    void Update()
    {
        FlipSprite();
        DespawnCheck();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!hasWaited)
        {
            rb.linearVelocityX = 0;
            hasWaited = true;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        Invoke("Charge", waitTime);
    }

    public void Freeze()
    {
        rb.linearVelocity = (rb.linearVelocity * 0.25f);
        isFrozen = true;
        spriteRenderer.color = Color.lightSkyBlue;
        Invoke("Unfreeze", 6f);
    }

    void Unfreeze()
    {
        isFrozen = false;
        spriteRenderer.color = baseColor;
    }

    void FlipSprite()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
            transform.right = rb.linearVelocity;
        if (rb.linearVelocity.x < 0)
        {
            if (transform.eulerAngles.z > 90 || transform.eulerAngles.z < -90)
            {
                spriteRenderer.flipY = true;
            }
            else spriteRenderer.flipY = false;
        }
        else if (rb.linearVelocity.x > 0)
        {
            if (transform.eulerAngles.z < 90 || transform.eulerAngles.z > -90)
            {
                spriteRenderer.flipY = false;
            }
            else spriteRenderer.flipY = true;
        }
    }
    void DespawnCheck()
    {
        if (transform.position.x <= -25 || transform.position.x >= 25)
            Destroy(gameObject);
    }

    void Charge()
    {
        animator.SetBool("isCharging", true);
        rb.constraints = RigidbodyConstraints2D.None;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.constraints = RigidbodyConstraints2D.FreezePositionY;
        if (goingRight)
        {
            rb.AddForce(Vector2.right * randomSpeed * 7);
        }
        else if(!goingRight)
        {
            rb.AddForce(Vector2.left * randomSpeed * 7);
        }
    }
}
