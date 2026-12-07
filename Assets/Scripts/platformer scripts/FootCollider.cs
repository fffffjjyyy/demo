using Unity.VisualScripting;
using UnityEngine;

public class FootCollider : MonoBehaviour
{
    public float JumpForce = 10f;
    private Rigidbody2D playerRb;
    private PlatformerMovement movement;
    void Start()
    {
        playerRb = GetComponentInParent<Rigidbody2D>();
        movement = GetComponentInParent<PlatformerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Enemy"))
        {
            if (movement.Inverted == false && playerRb.linearVelocity.y < 0)
            {
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, JumpForce);
                if (other.GetComponent<EnemyPatrol>())
                {
                    other.GetComponent<EnemyPatrol>().GotHit();
                }
            }
            else if (movement.Inverted == true && playerRb.linearVelocity.y > 0)
            {
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, -JumpForce);
                if (other.GetComponent<EnemyPatrol>())
                {
                    other.GetComponent<EnemyPatrol>().GotHit();
                }
            }
        }

    }
}
