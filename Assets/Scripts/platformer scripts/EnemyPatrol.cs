using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private SpriteRenderer sprite;
    private Animator animator;
    private Rigidbody2D rb;
    public Transform pointLeft;

    public Transform pointRight;

    private Transform currentPoint;

    public bool takingDamage = false;
    public bool isDead = false;
    public float speed = 4;

    public float health = 2;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentPoint = pointLeft.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if (!takingDamage)
        {
            if (currentPoint == pointRight) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (isDead) Destroy(gameObject);

        if(Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.5f)
        {
            if (currentPoint == pointRight) 
            {
                currentPoint = pointLeft;
                if (transform.rotation.z == 0) sprite.flipX = true;
                else sprite.flipX = false;  
            }
            else
            {
                currentPoint = pointRight;
                if (transform.rotation.z == 0) sprite.flipX = false;
                else sprite.flipX = true;
            }
        }
        
    }
    public void GotHit()
    {
        health = health - 1;
        if (health > 0)
        {
            animator.Play("damage");
        }
        else if (health <= 0)
        {
            animator.Play("death");
        }
    }
}
