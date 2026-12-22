// Mover2D.cs
// Put this on a 2D Square. It moves with the arrow keys or WASD.
using UnityEngine;
using UnityEngine.InputSystem;   // the Input System that new Unity 6 projects use

public class Mover2D : MonoBehaviour
{
    public float speed = 5f;     // units per second. Change it in the Inspector!

    void Update()
    {
        // 1. INPUT: which keys are down?
        Vector2 direction = ReadKeys();

        // 2. UPDATE: move. Time.deltaTime makes the speed the same on every computer.
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        // 3. RENDER: Unity draws the square for us.
    }

    Vector2 ReadKeys()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return Vector2.zero;          // no keyboard connected

        Vector2 d = Vector2.zero;
        if (k.leftArrowKey.isPressed  || k.aKey.isPressed) d.x -= 1;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) d.x += 1;
        if (k.downArrowKey.isPressed  || k.sKey.isPressed) d.y -= 1;
        if (k.upArrowKey.isPressed    || k.wKey.isPressed) d.y += 1;
        return d.normalized;                         // same speed on diagonals
    }
}
