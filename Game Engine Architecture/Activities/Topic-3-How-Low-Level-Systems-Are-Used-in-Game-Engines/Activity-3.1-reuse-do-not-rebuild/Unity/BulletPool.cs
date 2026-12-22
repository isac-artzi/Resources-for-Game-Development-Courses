// BulletPool.cs
// Put this on an empty GameObject called "Pool". Drag your bullet prefab into the slot.
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public Bullet bulletPrefab;       // only accepts a prefab that HAS the Bullet script
    public int startSize = 50;
    public int created = 0;           // watch this number in the Inspector

    readonly Queue<Bullet> shelf = new Queue<Bullet>();   // bullets that wait

    void Awake()                      // Awake runs before every Start, so the pool is ready first
    {
        for (int i = 0; i < startSize; i++) shelf.Enqueue(Create());
    }

    Bullet Create()
    {
        Bullet b = Instantiate(bulletPrefab, transform);
        b.gameObject.SetActive(false);
        created++;
        return b;
    }

    public Bullet Get()
    {
        if (shelf.Count > 0) return shelf.Dequeue();      // reuse
        Debug.LogWarning("Pool is empty. I make one more bullet. Try a bigger Start Size.");
        return Create();
    }

    public void Return(Bullet b)
    {
        b.gameObject.SetActive(false);                    // hide it, keep it
        shelf.Enqueue(b);
    }
}
