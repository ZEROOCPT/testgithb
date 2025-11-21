using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;
    public int bulletDamage = 5;
    public float shootCooldown = 2f;   // 2-second cooldown

    private float cooldownTimer = 0f;

    private Camera cam;
    private Animator anim;

    void Start()
    {
        cam = Camera.main;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Count cooldown timer
        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;

        // If left click AND cooldown finished
        if (Input.GetMouseButtonDown(0) && cooldownTimer <= 0f)
        {
            Shoot();
            cooldownTimer = shootCooldown; // Reset cooldown
        }
    }

    void Shoot()
    {
        if (anim != null)
            anim.SetTrigger("Shoot");

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        Vector2 direction = (mousePos - transform.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * bulletSpeed;

        bullet.GetComponent<Bullet>().damage = bulletDamage;
    }
}
