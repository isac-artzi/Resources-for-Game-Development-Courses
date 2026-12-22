// Collectible.cs
// Put this on a yellow Circle with a CircleCollider2D. Check "Is Trigger".
// The player needs a Collider2D, a Rigidbody2D (Gravity Scale 0) and the script PlayerHealth.
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerHealth>() == null) return;   // not the player

        GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}
