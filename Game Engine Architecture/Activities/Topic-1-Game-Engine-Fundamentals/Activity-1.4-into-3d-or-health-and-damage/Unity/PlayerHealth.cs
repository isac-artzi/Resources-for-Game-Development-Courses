// PlayerHealth.cs
// Put this on the player. The player also needs a Collider2D and a Rigidbody2D.
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);      // never below zero
        Debug.Log("Health: " + health);
        if (health == 0) Debug.Log("GAME OVER");
    }

    // Draws text on the screen. No Canvas is needed.
    void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 400, 50), health > 0 ? "Health: " + health : "GAME OVER");
    }
}
