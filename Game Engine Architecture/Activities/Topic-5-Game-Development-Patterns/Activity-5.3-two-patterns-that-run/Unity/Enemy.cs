// Enemy.cs
// OBSERVER PATTERN, the part that sends the news.
// The enemy says "I am dead". It does not know who listens.
using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static event Action<Enemy> Died;     // other scripts can subscribe to this

    public int health = 10;
    public int points = 1;

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health > 0) return;
        Died?.Invoke(this);                     // tell everybody who listens
        Destroy(gameObject);
    }
}
