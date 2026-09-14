using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerActions : MonoBehaviour
{
    public float speed = 5;
    public Rigidbody2D rb;
    public float chargetimer = 1f;
    public GameObject bullet;
    public SpriteRenderer spriteRenderer;
    public float lifetimer = 10f;
     [Header("UI Component")]
    public TMP_Text timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer =GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //I looked this up- I needed the player to rotate to the mouse cursor, but have never really used that method of control before
        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Vector2 direction = (Vector2)mouseWorldPosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
         transform.rotation = Quaternion.Euler(0, 0, angle-90); //the way I looked it up had the rotation off by 90 degrees, so the -90 there is my correction.

         lifetimer -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(lifetimer / 60f);
        int seconds = Mathf.FloorToInt(lifetimer % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
         
         if (lifetimer <= 0){
         SceneManager.LoadScene("GameOver");
         }



      Vector3 finalVelocity = new Vector3(0, 0, 0);

        if (Keyboard.current.dKey.isPressed) 
        {
            finalVelocity.x = speed;
        }
        if (Keyboard.current.aKey.isPressed) 
        {
            finalVelocity.x = -speed;
        }
        if (Keyboard.current.sKey.isPressed) 
        {
            finalVelocity.y = -speed;
        }
        if (Keyboard.current.wKey.isPressed) 
        {
            finalVelocity.y = speed;
        }
        
        rb.linearVelocity = finalVelocity;

        Vector3 playerPosition = transform.position;

        if (Mouse.current.leftButton.isPressed)
        {
            chargetimer -= Time.deltaTime;
        }

        if (chargetimer <= 0)
        {
            spriteRenderer.color = Color.blue;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (chargetimer <= 0)
            {

                Instantiate(bullet, transform.position, transform.rotation);
                chargetimer = 1f;
            }
            else
            {
                chargetimer = 1f;
            }
            
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
    if (collision.gameObject.tag == "Shield")
    {
    lifetimer += 10f;
    Destroy(collision.gameObject);
    }
    }
}
