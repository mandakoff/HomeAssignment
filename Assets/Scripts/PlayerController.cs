using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 8f;
    [SerializeField] private float horizontalSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private int maxJumps = 2;

    [Header("Speed Growth")]
    [SerializeField] private float maxForwardSpeed = 20f;
    [SerializeField] private float acceleration = 0.5f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    [Header("UI")]
    [SerializeField] private TMP_Text healthText;

    [Header("Damage Effect")]
    [SerializeField] private Renderer playerRenderer;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private int flashCount = 3;

    private Rigidbody rb;
    private int jumpsRemaining;
    private float horizontalInput;

    private Color originalColor;
    private Coroutine damageCoroutine;

    // --- Состояние бонусов ---
    private bool isInvulnerable = false;
    private Coroutine speedBoostCoroutine;
    private Coroutine invulnCoroutine;
    private float speedModifier = 1f;   // множитель скорости (1 = норм)

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        jumpsRemaining = maxJumps;
        UpdateHealthUI();

        if (playerRenderer == null)
        {
            playerRenderer = GetComponent<Renderer>();
        }

        if (playerRenderer != null)
        {
            originalColor = playerRenderer.material.color;
        }
    }

    private void Update()
    {
        // Влево / вправо
        horizontalInput = Input.GetAxis("Horizontal");

        // Прыжок
        if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpsRemaining--;
        }

        // Ускорение со временем
        forwardSpeed += acceleration * Time.deltaTime;
        forwardSpeed = Mathf.Clamp(forwardSpeed, 0f, maxForwardSpeed);
    }

    private void FixedUpdate()
    {
        // Движение вперёд с учётом buff-множителя
        Vector3 velocity = rb.linearVelocity;
        velocity.z = forwardSpeed * speedModifier;
        velocity.x = horizontalInput * horizontalSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
        }
    }

    // -------- ЗДОРОВЬЕ И УРОН --------

    public void TakeDamage(int amount)
    {
        // если неуязвимы – игнорируем урон
        if (isInvulnerable)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        // мигание
        if (playerRenderer != null)
        {
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
            }
            damageCoroutine = StartCoroutine(FlashDamage());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    private void Die()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth;
        }
    }

    private IEnumerator FlashDamage()
    {
        for (int i = 0; i < flashCount; i++)
        {
            playerRenderer.material.color = hitColor;
            yield return new WaitForSeconds(flashDuration);

            playerRenderer.material.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }

        damageCoroutine = null;
    }

    // -------- БОНУСЫ --------

    public void ApplySpeedBonus(float multiplier, float duration)
    {
        if (speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
        }
        speedBoostCoroutine = StartCoroutine(SpeedBoost(multiplier, duration));
    }

    public void ApplyInvulnerability(float duration)
    {
        if (invulnCoroutine != null)
        {
            StopCoroutine(invulnCoroutine);
        }
        invulnCoroutine = StartCoroutine(Invulnerability(duration));
    }

    private IEnumerator SpeedBoost(float multiplier, float duration)
    {
        float oldModifier = speedModifier;
        speedModifier = multiplier;

        yield return new WaitForSeconds(duration);

        speedModifier = oldModifier;
        speedBoostCoroutine = null;
    }

    private IEnumerator Invulnerability(float duration)
    {
        isInvulnerable = true;
        // тут можно добавить визуальный эффект неуязвимости
        yield return new WaitForSeconds(duration);
        isInvulnerable = false;
        invulnCoroutine = null;
    }
}
