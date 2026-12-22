// BulletSpawner.cs
// Put this on an empty GameObject called "Spawner".
// Leave "Pool" empty = create and destroy. Drag the Pool object in = reuse.
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public Bullet bulletPrefab;
    public BulletPool pool;                 // may stay empty
    public float bulletsPerSecond = 20f;

    float waiting;

    void Update()
    {
        waiting += Time.deltaTime * bulletsPerSecond;
        while (waiting >= 1f)               // "while" also catches up after a slow frame
        {
            waiting -= 1f;
            Bullet b = (pool != null) ? pool.Get() : Instantiate(bulletPrefab);
            b.Launch(pool, transform.position, transform.rotation);
        }
    }
}
