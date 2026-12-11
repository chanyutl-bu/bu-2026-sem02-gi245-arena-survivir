using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public int damage = 15;
    public float lifeTime = 2f;

    private Action<Bullet> returnToPool;
    private float expiresAt;
    private bool inUse;

    public void PrepareForFire(Action<Bullet> release)
    {
        returnToPool = release;
        expiresAt = Time.time + lifeTime;
        inUse = true;
    }

    private void Update()
    {
        if (!inUse) return;
        if (Time.time >= expiresAt)
        {
            FinishUse();
            return;
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActiveAndEnabled &&
            other.TryGetComponent<DirtyEnemy>(out DirtyEnemy enemy) && enemy.isActiveAndEnabled)
        {
            FinishUse(enemy);
        }
    }

    private void FinishUse(DirtyEnemy hit = null)
    {
        if (!inUse) return;
        inUse = false;

        try
        {
            if (hit != null) hit.TakeDamage(damage);
        }
        finally
        {
            returnToPool(this);
        }
    }
}
