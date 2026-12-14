using UnityEngine;

public class LootEnemyController : MobileEnemyController
{
    public GameObject shield;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewTarget();
            }
        }
        if (lifetimer <= 0)
        {
            Destroy(gameObject);
            Instantiate(shield, transform.position, Quaternion.identity);
        }
    }
}
