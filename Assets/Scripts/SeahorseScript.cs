using UnityEngine;

public class SeahorseScript : MonoBehaviour
{
    [SerializeField] float minSpeed = 75f;
    [SerializeField] float maxSpeed = 125f;
    float speedCap = 5f;
    float speedFloor = 3f;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    bool isFrozen = false;
    Color baseColor;
    float randomSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        randomSpeed = Random.Range(minSpeed, maxSpeed);
        baseColor = spriteRenderer.color;
        ChooseAngle();
    }

    void Update()
    {
        SpeedCheck();
        FlipSprite();
        DespawnCheck();
    }

    void ChooseAngle()
    {
        float yDir = Mathf.Sign(Random.Range(-1f, 1f));
        if (transform.position.x < 0)
        {
            rb.AddForce(new Vector2(0.71f, yDir * 0.71f) * randomSpeed);
        }
        else
            rb.AddForce(new Vector2(-0.71f, yDir * 0.71f) * randomSpeed);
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
        rb.linearVelocity = (rb.linearVelocity * 4f);
        isFrozen = false;
        spriteRenderer.color = baseColor;
    }

    void FlipSprite()
    {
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
    void SpeedCheck()
    {
        if (!isFrozen)
        {
            Vector2 currentVelocity = rb.linearVelocity;
            float magnitude = currentVelocity.magnitude;
            if (magnitude > speedCap)
            {
                currentVelocity = currentVelocity.normalized * speedCap;
            }
            else if (magnitude > 0f && magnitude < speedFloor)
            {
                currentVelocity = currentVelocity.normalized * speedFloor;
            }
            rb.linearVelocity = currentVelocity;
        }
    }

    void DespawnCheck()
    {
        if (transform.position.x <= -25 || transform.position.x >= 25)
            Destroy(gameObject);
    }
}
