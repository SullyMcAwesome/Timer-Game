using Unity.VisualScripting;
using UnityEngine;

public class MobileEnemyController : PlayerController
{
    public Vector2 targetPosition;
    public float angleOffset = -90f;
    public float waitTime;
    public float waitTimer;
    public Transform player;
    public float rotationSpeed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootCooldown = Random.Range(1.5f, 2.5f);
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
        PickNewTarget();
    }

    // Update is called once per frame
    void Update()
    {

        if (player == null) return;
        Vector2 direction = (player.position - transform.position).normalized;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + angleOffset;
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        shootCooldown -= Time.deltaTime;
        if (shootCooldown <= 0)
        {
            Fire();
            shootCooldown = Random.Range(2, 3);
        }
        if (lifetimer <= 0) {

            Die();
        }
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewTarget();
            }
        }
    }

    public void Fire()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        audioSource.PlayOneShot(laser);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag ("PlayerBullet"))
        {
            TakeDamage();
        }
    }

    public void Die() {
        AudioSource.PlayClipAtPoint(thud, transform.position);
        Destroy(gameObject);
    }
    public void PickNewTarget()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        targetPosition = new Vector2(randomX, randomY);
        waitTimer = waitTime;
    }

}