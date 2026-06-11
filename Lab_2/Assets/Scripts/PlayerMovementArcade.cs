using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 
using TMPro;

public class PlayerMovementArcade : MonoBehaviour
{
    [Header("Movement Settings")]
    public float jumpForce = 12f;
    public float autoSpeed = 5f; // Швидкість автоматичного бігу
    public LayerMask groundLayer;
    public float rayDistance = 1.3f;

    [Header("Audio Elements")]
    public AudioSource audioSource;
    public AudioClip stepSound;
    public AudioClip jumpSound;

    [Header("UI Elements")]
    public TextMeshProUGUI uiText; // Сюди перетягнемо наш ArcadeUI

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    
    // Статичні змінні зберігають значення рахунку та життів між перезапусками сцени
    private static int score = 0;
    private static int lives = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 3f; // Важка аркадна гравітація для чітких стрибків
        
        UpdateUI();
    }

    void Update()
    {
        // 1. Перевірка землі за допомогою Raycast
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);
        isGrounded = hit.collider != null;

        // 2. Автоматичний рух вперед (прибираємо стрілочки керування)
        rb.linearVelocity = new Vector2(autoSpeed, rb.linearVelocity.y);
        anim.SetBool("IsRunning", true);

        // Керування аудіосистемою кроків під час бігу
        if (isGrounded && !audioSource.isPlaying)
        {
            audioSource.clip = stepSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        else if (!isGrounded && audioSource.clip == stepSound)
        {
            audioSource.Stop();
        }

        // Автоматичне нарахування очок за час виживання (кожні 60 кадрів)
        if (Time.frameCount % 60 == 0) 
        {
            score += 10;
            UpdateUI();
        }

        // 3. Однокнопкове керування (Стрибок виключно на Пробіл)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("JumpTrigger");
            audioSource.PlayOneShot(jumpSound); // Накладання ефекту стрибка
        }
    }

    // Обробка зіткнення з тригерами пасток
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            lives--;
            if (lives <= 0)
            {
                // Повний програш — скидаємо показники
                score = 0;
                lives = 3;
                Debug.Log("Game Over! Вставте 25 центів.");
            }
            
            // Перезапуск поточного забігу
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void UpdateUI()
    {
        if (uiText != null)
        {
            uiText.text = $"SCORE: {score:D5}\nLIVES: {lives}";
        }
    }
}