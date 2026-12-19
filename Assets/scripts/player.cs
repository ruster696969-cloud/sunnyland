using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    [Header("Настройка движения")]
    public float speed = 5f;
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

    [Header("Пистолет")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    private bool isGrounded;
    private bool isSwimming = false;
    private Rigidbody2D rb;
    private Animator anim;
    private float horizontal_input;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        horizontal_input = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(horizontal_input * speed, rb.linearVelocity.y);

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
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 4f);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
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
        else if (horizontal_input != 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            if (bullet.TryGetComponent(out Bullet bulletScript))
            {
                bulletScript.direction = Mathf.Sign(transform.localScale.x);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Crystal"))
        {
            crystals++;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Spike"))
        {
            TakeDamage(25);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = true;
            rb.gravityScale = 0.4f;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = false;
            rb.gravityScale = 3f;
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
