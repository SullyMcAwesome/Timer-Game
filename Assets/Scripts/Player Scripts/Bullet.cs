using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        
         Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Vector2 direction = ((Vector2)mouseWorldPosition - (Vector2)transform.position).normalized;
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
            Destroy(gameObject);
            
        }
        if (collision.gameObject.tag == "Enemy Drop")
        {
            Destroy(gameObject);

        }
        if (collision.gameObject.tag == "wall")
        {
            Destroy(gameObject);

        }

    }

}
