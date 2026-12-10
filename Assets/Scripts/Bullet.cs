using UnityEngine;

/// <summary>
/// กระสุนเวท Arcane Bolt
/// </summary>
public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public int damage = 15;
    public float lifeTime = 2f;

    void Start()
    {
        // ทำลายกระสุนเมื่อหมดอายุ
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<DirtyEnemy>(out DirtyEnemy enemy))
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
