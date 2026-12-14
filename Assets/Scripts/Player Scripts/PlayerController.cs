using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MasterController
{
    public AudioSource audioSource;
    public AudioClip laser;
    public AudioClip thud;
    public Transform firePoint;
    [Header("UI Component")]
    public TMP_Text timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer =GetComponent<SpriteRenderer>();
        shootCooldown = 0f;
        lifetimer = 30f;
        speed = 5;
 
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
         shootCooldown -= Time.deltaTime;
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

        if (Mouse.current.leftButton.isPressed && shootCooldown < 0)
        {
            Shoot();
        }

       
            
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "EnemyBullet")
        {
            TakeDamage();
            audioSource.PlayOneShot(thud);
        }
  
    if (collision.gameObject.tag == "Shield")
    {
    lifetimer = 30f;
    Destroy(collision.gameObject);
    }
    }
    public void Shoot() 
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        audioSource.PlayOneShot(laser);
        shootCooldown = .25f;
    }
    public void TakeDamage() 
    {
        lifetimer -= 2f;
    
    }
}
