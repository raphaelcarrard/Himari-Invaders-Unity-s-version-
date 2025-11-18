using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    public float speed = 6f;
    public float lifetime = 5f;
    public bool hasHit = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }


    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        hasHit = true;
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null) {
                GameManager.instance.PlayerHit();
            }
            Destroy(gameObject);
        }
    }
}
