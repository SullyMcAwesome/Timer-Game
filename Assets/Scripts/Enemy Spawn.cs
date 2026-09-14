using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public float spawntimer = 1f;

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
            
            spawntimer = 10f;
        }



    }
}
