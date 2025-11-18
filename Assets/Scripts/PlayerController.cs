using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{

    public float speed = 6f;
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float fireRate = 0.25f;
    public AudioClip shootSFX;
    public Joystick joystick;
    public bool canControl = true;
    float nextFire = 0f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        joystick = GameObject.Find("JoystickBG").GetComponent<Joystick>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.isGameOver)
        {
            return;
        }
        if (!canControl)
        {
            rb.linearVelocity = Vector2.zero;
            CrossPlatformInputManager.SetButtonUp("Fire1");
            return;
        }
        float h = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        float halfWidth = 4.34f;
        pos.x = Mathf.Clamp(pos.x, -halfWidth, halfWidth);
        transform.position = pos;
        float move = joystick.Horizontal();
        transform.Translate(Vector2.right * move * speed *  Time.deltaTime);
        if (CrossPlatformInputManager.GetButton("Fire1") && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || bulletSpawn == null)
        {
            return;
        }
        Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        AudioManager.instance.PlaySFX(shootSFX);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet") || other.CompareTag("Enemy"))
        {
            GameManager.instance.PlayerHit();
        }
    }
}
