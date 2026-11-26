using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float acceleration = 20f;
    public float speedBoostMultiplier = 2f;
    private float currentSpeed;
    private float boostTimer = 0f;

    [Header("Health")]
    public int maxHealth = 3;
    public float hazardRespawnDelay = 3f;
    private int currentHealth;

    [Header("Score")]
    private int score = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    [Header("Mobile Controls")]
    public VirtualJoystick joystick;
    public bool useTilt = true;
    public float tiltSensitivity = 2f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentSpeed = moveSpeed;

        UpdateUI();

        Debug.Log("Игра началась. Здоровье: " + currentHealth + ", Счёт: " + score);
    }

    void Update()
    {
        Vector2 joystickInput = joystick != null ? joystick.GetInput() : Vector2.zero;
        Vector2 tiltInput = ReadTilt();
        Vector2 keyboardInput = ReadKeyboard();

        if (joystickInput.magnitude > 0.1f)
        {
            moveInput = joystickInput;
        }
        else if (tiltInput.magnitude > 0.1f)
        {
            moveInput = tiltInput;
        }
        else
        {
            moveInput = keyboardInput;
        }

        if (boostTimer > 0)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0)
            {
                currentSpeed = moveSpeed;
                Debug.Log("Ускорение закончилось. Скорость: " + currentSpeed);
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 target = moveInput * currentSpeed;
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, target, acceleration * Time.fixedDeltaTime);
    }

    Vector2 ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y = 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y = -1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x = 1f;
        return new Vector2(x, y).normalized;
    }

    Vector2 ReadTilt()
    {
        if (!useTilt || !SystemInfo.supportsAccelerometer) return Vector2.zero;

        Vector3 acc = Input.acceleration;
        return Vector2.ClampMagnitude(new Vector2(acc.x, acc.y) * tiltSensitivity, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Score"))
        {
            score += 10;
            Debug.Log("Очки! Счёт: " + score);
            Destroy(other.gameObject);
            UpdateUI();
        }
        else if (other.CompareTag("Damage"))
        {
            currentHealth -= 1;
            Debug.Log("Урон! Здоровье: " + currentHealth);
            StartCoroutine(RespawnHazard(other.gameObject));
            UpdateUI();

            if (currentHealth <= 0)
            {
                Debug.Log("Игра окончена. Перезапуск...");
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
        else if (other.CompareTag("Speed"))
        {
            currentSpeed = moveSpeed * speedBoostMultiplier;
            boostTimer = 3f;
            Debug.Log("Ускорение! Скорость: " + currentSpeed + " на 3 секунды");
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Health"))
        {
            currentHealth = Mathf.Min(currentHealth + 1, maxHealth);
            Debug.Log("Здоровье! Теперь: " + currentHealth);
            Destroy(other.gameObject);
            UpdateUI();
        }
    }

    IEnumerator RespawnHazard(GameObject hazard)
    {
        Vector3 start = hazard.transform.position;
        hazard.SetActive(false);
        yield return new WaitForSeconds(hazardRespawnDelay);
        hazard.transform.position = start;
        hazard.SetActive(true);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Счёт: " + score;
        if (healthText != null) healthText.text = "Жизни: " + currentHealth;
    }
}
