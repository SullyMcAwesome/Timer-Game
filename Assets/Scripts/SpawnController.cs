using UnityEngine;

public class SpawnController : MasterController
{
    public float spawntimer = 2f;
    public float spawnInterval = 9f;

    public int currentWave = 1;
    public int enemyTotal = 3;
    public int enemiesAddedPerWave = 2;
    public int maxEnemiesPerWave = 30;

    public int enemyOne;
    public int enemyTwo;

    public GameObject MobileEnemy;
    public GameObject TurretEnemy;
    public GameObject enemyWithPrize;



    void Update()
    {
        spawntimer -= Time.deltaTime;

        if (spawntimer <= 0f)
        {
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        enemyOne = Random.Range(1, enemyTotal);
        enemyTwo = enemyTotal - enemyOne;

        for (int i = 0; i < enemyOne; i++)
        {
            SpawnEnemy(MobileEnemy);
   
        }

        for (int n = 0; n < enemyTwo; n++)
        {
            SpawnEnemy(TurretEnemy);
     
        }
        SpawnEnemy(enemyWithPrize);

        currentWave++;
        enemyTotal = Mathf.Min(enemyTotal + enemiesAddedPerWave, maxEnemiesPerWave);

        spawntimer = spawnInterval;
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector2 spawnPosition = new Vector2(randomX, randomY);
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}

