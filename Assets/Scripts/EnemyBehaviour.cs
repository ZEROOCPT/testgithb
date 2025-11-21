using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public float moveSpeed = 3.0f;
    private Transform player;
    private Rigidbody2D rb;
    public int damage = 10;

    // === Added HP ===
    public int maxHP = 20;
    private int currentHP;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;

        currentHP = maxHP; // set HP
    }

    void Update()
    {
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            rb.linearVelocity = direction * moveSpeed;

            // === Flip fixed ===
            if (direction.x > 0.01f)
            {
                transform.localScale = new Vector3(-1, 1, 1); // Right
            }
            else if (direction.x < -0.01f)
            {
                transform.localScale = new Vector3(1, 1, 1);  // Left
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // === Add public damage function so bullets can call it ===
    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;
        Debug.Log("hi");
        if (currentHP <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
               
                playerHealth.TakeDamage(damage);
            }

            
        }
    }
}
