// Mover3D.cs
// Put this on a Cube. It moves on the ground with the arrow keys or WASD.
using UnityEngine;
using UnityEngine.InputSystem;

public class Mover3D : MonoBehaviour
{
    public float speed = 5f;     // meters per second

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        Vector3 d = Vector3.zero;
        if (k.leftArrowKey.isPressed  || k.aKey.isPressed) d.x -= 1;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) d.x += 1;
        if (k.downArrowKey.isPressed  || k.sKey.isPressed) d.z -= 1;   // z is forward and back
        if (k.upArrowKey.isPressed    || k.wKey.isPressed) d.z += 1;   // y is up, so we leave it alone

        transform.position += d.normalized * speed * Time.deltaTime;
    }
}
