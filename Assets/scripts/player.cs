using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class player : MonoBehaviour
{
    [Header("Настройка движения")]
    public float speed = 5f;
    public float swimSpeed = 2.2f;    // Скорость плавания в воде (меньше обычной)
    public float swimUpSpeed = 2.5f;  // Скорость всплытия на пробел
    public float jumpForce = 7f;

    [Header("Проверка земли")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Здоровье и Кристаллы")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public int crystals = 0;
    public TextMeshProUGUI crystalsText;
    public GameObject winPanel;

    [Header("Пистолет")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Звуки")]
    public AudioClip jumpSound;
    public AudioClip shootSound;
    public AudioClip crystalSound;
    public AudioClip hurtSound;

    private bool isGrounded;
    private Vector3 respawnPoint;
    private bool isSwimming = false;
    private float defaultGravity;
    private float defaultDamping;
    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;
    private float horizontal_input;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        defaultGravity = rb.gravityScale;
        defaultDamping = rb.linearDamping;
        currentHealth = maxHealth;
        respawnPoint = transform.position;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        horizontal_input = Input.GetAxisRaw("Horizontal");

        // Выбираем скорость: в воде плывём медленнее (swimSpeed), на суше бежим как обычно (speed)
        float currentSpeed = isSwimming ? swimSpeed : speed;
        rb.linearVelocity = new Vector2(horizontal_input * currentSpeed, rb.linearVelocity.y);

        if (anim != null)
        {
            anim.SetBool("isRunning", horizontal_input != 0 && !isSwimming);
            anim.SetBool("isSwimming", isSwimming);
        }

        Flip();

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        if (isSwimming)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, swimUpSpeed);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (audioSource != null && jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))
        {
            Shoot();
        }
    }

    private void Flip()
    {
        if (horizontal_input > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horizontal_input < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);
            if (bullet.TryGetComponent(out Bullet bulletScript))
            {
                bulletScript.direction = Mathf.Sign(transform.localScale.x);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (audioSource != null && hurtSound != null) audioSource.PlayOneShot(hurtSound);
        currentHealth -= damage;
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
            if (healthSlider != null) healthSlider.value = currentHealth;
            transform.position = respawnPoint;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Crystal"))
        {
            crystals++;
            if (crystalsText != null) crystalsText.text = "Кристаллы: " + crystals;
            if (audioSource != null && crystalSound != null) audioSource.PlayOneShot(crystalSound);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Spike"))
        {
            TakeDamage(25);
        }
        else if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
        }
        else if (other.CompareTag("Finish"))
        {
            if (winPanel != null) winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = true;
            rb.gravityScale = 0.25f;   // Погружается медленнее
            rb.linearDamping = 3f;     // Сопротивление воды
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = false;
            rb.gravityScale = defaultGravity;
            rb.linearDamping = defaultDamping;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}



