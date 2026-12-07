using UnityEngine;

/// <summary>
/// [w1-dirty] กระสุนเวท Arcane Bolt (คงไว้ใน w1-solution, รอเปลี่ยนเป็น ObjectPool ใน W3)
/// </summary>
public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public int damage = 15;
    public float lifeTime = 2f;

    void Start()
    {
        // [BS-08] Destroy ตามเวลา (รอ ObjectPool ใน W3)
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
