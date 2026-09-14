using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public float spawntimer = 1f;
    public GameObject Enemy;
    public GameObject enemyWithPrize;

    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4.5f;
    public float maxY = 4.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spawntimer -= Time.deltaTime;

        if (spawntimer <= 0f)
        {
            int n = 0;
            while (n < 5){
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector2 spawnPosition = new Vector2(randomX, randomY);
            Instantiate(Enemy, spawnPosition, Quaternion.identity);
            n++;
            }
            }
             if (spawntimer <= 0f){
             float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector2 spawnPosition = new Vector2(randomX, randomY);
            Instantiate(enemyWithPrize, spawnPosition, Quaternion.identity);
            spawntimer = 9f;
             }

        }



    }
    


