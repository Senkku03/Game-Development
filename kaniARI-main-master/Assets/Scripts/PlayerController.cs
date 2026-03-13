using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Respawn Settings")]
    public float respawnDelay = 1.5f;

    [Header("Movement Stats")]
    public float moveSpeed = 1.75f;
    public float jumpForce = 3.5f;

    [Header("Custom Controls")]
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Detection")]
    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private Collider2D coll;

    private bool isGrounded;
    private bool isDead = false;

    // Store starting position for respawn
    private Vector3 startingPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();

        rb.freezeRotation = true;

        // Remove wall sticking
        if (coll != null)
        {
            PhysicsMaterial2D zeroFrictionMaterial = new PhysicsMaterial2D("ZeroFriction");
            zeroFrictionMaterial.friction = 0f;
            zeroFrictionMaterial.bounciness = 0f;
            coll.sharedMaterial = zeroFrictionMaterial;
        }

        // Store initial position for respawn
        startingPosition = transform.position;

        // Ensure Player_death animation is not looping
        if (anim != null)
            anim.SetBool("isDead", false);
    }

    void Update()
    {
        if (isDead) return;

        HandleMovement();
        HandleJump();
    }

    void HandleMovement()
    {
        float xVelocity = 0;

        if (Input.GetKey(moveLeftKey))
        {
            xVelocity = -moveSpeed;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (Input.GetKey(moveRightKey))
        {
            xVelocity = moveSpeed;
            transform.localScale = new Vector3(1, 1, 1);
        }

        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);

        if (anim != null)
            anim.SetBool("Player_run", xVelocity != 0);
    }

    void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (anim != null)
        {
            anim.SetBool("isGrounded", isGrounded);
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
        }

        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (anim != null)
                anim.SetTrigger("Player_jump");

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(AudioManager.Instance.jump);
        }
    }

    // Called when player dies
    public void Die()
    {
        if (isDead) return;

        isDead = true;

        // Stop movement and disable physics
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        // Disable collider to prevent multiple triggers
        if (coll != null)
            coll.enabled = false;

        // Set Animator isDead parameter
        if (anim != null)
            anim.SetBool("isDead", true);

        // Play death SFX
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.death);

        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        // Wait for death animation + respawn delay
        yield return new WaitForSeconds(respawnDelay);

        // Reset player position
        transform.position = startingPosition;

        // Re-enable physics and collider
        rb.simulated = true;
        if (coll != null)
            coll.enabled = true;

        // Reset death state in animator
        if (anim != null)
            anim.SetBool("isDead", false);

        isDead = false;
    }
}