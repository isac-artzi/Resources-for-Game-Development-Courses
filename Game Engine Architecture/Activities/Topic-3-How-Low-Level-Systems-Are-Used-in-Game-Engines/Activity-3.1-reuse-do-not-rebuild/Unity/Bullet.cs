// Bullet.cs
// Put this on your bullet PREFAB. The same prefab works with and without the pool.
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    float age;
    BulletPool pool;      // empty (null) when we do not use a pool

    // The spawner calls this every time the bullet is fired.
    public void Launch(BulletPool owner, Vector3 position, Quaternion rotation)
    {
        pool = owner;
        age = 0f;                                             // reset! Old values stay in a reused object
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        age += Time.deltaTime;
        if (age < lifetime) return;

        if (pool != null) pool.Return(this);                  // back on the shelf
        else Destroy(gameObject);                             // thrown away
    }
}
