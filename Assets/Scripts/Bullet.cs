using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet : MonoBehaviour
{
    public float speed = 30f;
    public Rigidbody2D rb;
    private TrailRenderer trail;
    public GameObject ShieldCharge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trail = GetComponent<TrailRenderer>();
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, .1f);
         Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Vector2 direction = (Vector2)mouseWorldPosition - (Vector2)transform.position;
        Vector3 finalVelocity = new Vector3(direction.x, direction.y, 0);
        rb.linearVelocity = finalVelocity * speed;
    }

    // Update is called once per frame
    void Update()
    {
       
    }


        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Destroy(collision.gameObject);
            
        }
        if (collision.gameObject.tag == "Enemy Drop")
        {
            
            Instantiate(ShieldCharge, collision.gameObject.transform.position, collision.gameObject.transform.rotation);
            Destroy(collision.gameObject);
           
           
        }
    }

}
