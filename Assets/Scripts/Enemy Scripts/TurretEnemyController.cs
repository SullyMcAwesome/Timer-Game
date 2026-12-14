using UnityEngine;

public class TurretEnemyController : MobileEnemyController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootCooldown = Random.Range(2.5f, 4f);
    }

    // Update is called once per frame
    void Update()
    {
        shootCooldown -= Time.deltaTime;
        if (lifetimer <= 0)
        {
            Destroy(gameObject);
        }
        if (shootCooldown <= 0)
        {
            Fire();
            shootCooldown = Random.Range(.5f, 1f);
        }
    }
}
