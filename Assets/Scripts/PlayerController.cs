using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float thrustForce = 400.0f;
    [SerializeField] float maxSpeed = 8f;
    [SerializeField] TMPro.TextMeshProUGUI scoreText;
    [SerializeField] GameController gameController;
    [SerializeField] ParticleSystem explosionEffect;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip shieldAudio;
    [SerializeField] AudioClip freezeAudio;
    [SerializeField] GameObject shieldSprite;
    [SerializeField] EyesScript eyesScript;
    public Vector2 eyeDirection;
    private float elapsedTime = 0f;
    public float score = 0f;
    public float scoreMultiplier = 10f;
    public int absolutescore;
    public bool shieldActive = false;
    public bool slowActive = false;
    public bool inputDisabled = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        UpdateScore();
        Thrust();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Enemy");
        int sharkIndex = LayerMask.NameToLayer("Shark");
        if (other.gameObject.layer == layerIndex)
        {
            if (shieldActive)
            {
                shieldActive = false;
                shieldSprite.SetActive(false);
                DisableInput("Enemy");
                return;
            }
            audioSource.Stop();
            Instantiate(explosionEffect, transform.position, transform.rotation);
            gameController.TriggerGameOver();
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == sharkIndex)
        {
            if (shieldActive)
            {
                shieldActive = false;
                shieldSprite.SetActive(false);
                DisableInput("Shark");
                return;
            }
            audioSource.Stop();
            Instantiate(explosionEffect, transform.position, transform.rotation);
            gameController.TriggerGameOver();
            Destroy(gameObject);
        }
        else
            return;
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        int shieldIndex = LayerMask.NameToLayer("ShieldPU");
        int slowIndex = LayerMask.NameToLayer("SlowPU");
        if (other.gameObject.layer == shieldIndex)
        {
            shieldActive = true;
            audioSource.PlayOneShot(shieldAudio);
            shieldSprite.SetActive(true);
            other.gameObject.SetActive(false);
        }
        else if (other.gameObject.layer == slowIndex)
        {
            foreach (var obstacle in FindObjectsByType<BlowfishScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                obstacle.Freeze();
            }
            foreach (var obstacle in FindObjectsByType<SeahorseScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                obstacle.Freeze();
            }
            foreach (var obstacle in FindObjectsByType<SharkScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                obstacle.Freeze();
            }
            slowActive = true;
            audioSource.PlayOneShot(freezeAudio);
            Invoke("SetSlowInactive", 7f);
            other.gameObject.SetActive(false);
        }
    }

    void Thrust()
    {
        if (inputDisabled)
            return;
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseScreen = Mouse.current.position.ReadValue();
            float zDist = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, zDist));

            Vector2 direction = (mouseWorld - transform.position).normalized;
            eyesScript.SetEyes(direction);
            rb.AddForce(direction * thrustForce * Time.deltaTime);
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
    }

    void UpdateScore()
    {
        if (gameController == null)
            return;

        elapsedTime += Time.deltaTime;
        score = elapsedTime * scoreMultiplier;
        absolutescore = Mathf.FloorToInt(score);
        scoreText.text = $"Score: {absolutescore}";
    }

    void SetSlowInactive()
    {
        slowActive = false;
    }

    public void DisableInput(string enemyType)
    {
        if (enemyType == "Shark")
        {
            inputDisabled = true;
            Invoke("ReenableInput", 0.3f);
        }
        else if (enemyType == "Enemy")
        {
            inputDisabled = true;
            Invoke("ReenableInput", 0.1f);
        }
    }

    void ReenableInput()
    {
        inputDisabled = false;
    }
}
