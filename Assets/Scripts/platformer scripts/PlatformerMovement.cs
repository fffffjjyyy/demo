using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlatformerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public float KnockbackForceSide = 10f;
    public float KnockbackForceJump = 5f;
    private float moveDir = 0;
    private Rigidbody2D rb;

    private bool isGrounded = true;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
        public LayerMask groundLayer;
    public LayerMask platformLayer;

    private Animator animator;
    private SpriteRenderer sprite;

    private Vector3 spawnLocation;
    public GameObject spxPlayer;

    // below are all new varibles
    public float invertTimer;
    public bool Inverted = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        invertTimer += Time.deltaTime;
           if (Input.GetKey(KeyCode.A))
            {
               moveDir = -1; // left
            }
        if (Input.GetKey(KeyCode.D)) moveDir = 1;  // right

        if ((!Input.GetKey(KeyCode.A)) && (!Input.GetKey(KeyCode.D)) || /*pressing non*/ (Input.GetKey(KeyCode.A)) && (Input.GetKey(KeyCode.D))) /* pressing both */
        {
            moveDir = 0;
        }

       if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if(Inverted)
        { 
           if (rb.linearVelocity.x < 0) sprite.flipX = false;
           else if (rb.linearVelocity.x > 0) sprite.flipX = true;
        }
        else
        {
            if (rb.linearVelocity.x < 0) sprite.flipX = true;
            else if (rb.linearVelocity.x > 0) sprite.flipX = false;
        }
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if(isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);


        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if(transform.position.y < -7 || transform.position.y > 12)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void FixedUpdate()
    {
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(spxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(other.gameObject);
        }
        else if(other.CompareTag("Enemy") && isGrounded)
        {
            gettingKnockback = true;
            if(other.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(KnockbackForceSide, KnockbackForceJump);
            }
            else
            {
                rb.linearVelocity = new Vector2(-KnockbackForceSide, KnockbackForceJump);
            }
        }
        if(other.CompareTag("GravInvert") && invertTimer > .5f)
        {
            gameObject.transform.Rotate(0, 0, 180);
            rb.gravityScale = -rb.gravityScale;
            moveDir = -moveDir;
            jumpForce = -jumpForce;
            invertTimer = 0;
            Inverted = !Inverted;
            KnockbackForceJump = -KnockbackForceJump;
        }
    }
}
