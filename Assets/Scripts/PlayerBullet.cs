using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{

    public float speed = 10f;
    public int damage = 1;

    void Update()
    {
       transform.Translate(Vector3.up * speed * Time.deltaTime);
        if (Mathf.Abs(transform.position.y) > 20f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Enemy>(out Enemy e))
        {
            e.Hit(damage);
            Destroy(gameObject);
        }
    }
}
