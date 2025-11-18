using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public int health = 1;
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public AudioClip deathSFX;
    public AudioClip shootSFX;
    public float minShootDelay = 1f;
    public float maxShootDelay = 3f;
    private float shootTimer;

    private void Start()
    {
        LevelManager.instance.RegisterEnemy();
        ResetShootTimer();
    }

    void Update()
    {
        ShootCountdown();
    }

    void ShootCountdown()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Shoot();
            ResetShootTimer();
        }
    }

    void ResetShootTimer()
    {
        shootTimer = Random.Range(minShootDelay, maxShootDelay);
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        AudioManager.instance.PlaySFX(shootSFX);
    }

    public void Hit(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        AudioManager.instance.PlaySFX(deathSFX);
        LevelManager.instance.EnemyKilled();
        Destroy(gameObject);
    }

}
