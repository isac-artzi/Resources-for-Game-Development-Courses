// DamageZone.cs
// Put this on a red Square with a BoxCollider2D. Check "Is Trigger" on the collider.
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damage = 10;

    // Runs ONE time when something enters the zone, not on every frame.
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null) player.TakeDamage(damage);
    }
}
