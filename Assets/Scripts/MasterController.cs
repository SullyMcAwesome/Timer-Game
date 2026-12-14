using UnityEngine;

public class MasterController : MonoBehaviour
{
    public float minX = -7.5f;
    public float maxX = 7.5f;
    public float minY = -4.5f;
    public float maxY = 4.5f;

    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public GameObject bulletPrefab;
    public float shootCooldown;
    public float lifetimer;
    public float speed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
