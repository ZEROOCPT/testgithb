using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 5;
    public float lifetime = 2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // === Hit wall tilemap ===
        if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

        // === Hit enemy ===
        EnemyBehaviour enemy = collision.GetComponent<EnemyBehaviour>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
