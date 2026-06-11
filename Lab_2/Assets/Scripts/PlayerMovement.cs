using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;
    public LayerMask groundLayer;
    public float rayDistance = 1.3f;

    [Header("Audio Settings")]
    public AudioSource audioSource; // Сюди перетягни компонент AudioSource з чоловічка
    public AudioClip stepSound;    // Сюди перетягни файл walking-cartoon-4
    public AudioClip jumpSound;    // Сюди перетягни файл cartoon-jump

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 3f;
    }

    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);
        isGrounded = hit.collider != null;

        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        anim.SetBool("IsRunning", moveInput != 0);

        // --- ЛОГІКА ЗВУКУ КРОКІВ ---
        if (isGrounded && moveInput != 0)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.clip = stepSound;
                audioSource.loop = true; // Кроки мають повторюватися
                audioSource.Play();
            }
        }
        else if (audioSource.clip == stepSound)
        {
            audioSource.Stop();
        }

        // --- ЛОГІКА СТРИБКА ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            anim.SetTrigger("JumpTrigger");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // Використовуємо PlayOneShot, щоб звук стрибка наклався на кроки
            audioSource.PlayOneShot(jumpSound);
        }

        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }
}