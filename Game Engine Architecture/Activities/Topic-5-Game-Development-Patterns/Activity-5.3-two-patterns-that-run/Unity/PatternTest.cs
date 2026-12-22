// PatternTest.cs
// Tests the two patterns before you add a real game.
// 1, 2, 3 = create an enemy.  Space = hit all enemies.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PatternTest : MonoBehaviour
{
    public EnemyFactory factory;
    readonly List<Enemy> alive = new List<Enemy>();

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.digit1Key.wasPressedThisFrame) Spawn(EnemyType.Grunt);
        if (k.digit2Key.wasPressedThisFrame) Spawn(EnemyType.Runner);
        if (k.digit3Key.wasPressedThisFrame) Spawn(EnemyType.Boss);

        if (k.spaceKey.wasPressedThisFrame)
        {
            alive.RemoveAll(e => e == null);            // forget the dead ones
            foreach (Enemy e in alive) e.TakeDamage(10);
        }
    }

    void Spawn(EnemyType type)
    {
        Vector3 place = new Vector3(Random.Range(-5f, 5f), Random.Range(-3f, 3f), 0);
        alive.Add(factory.Create(type, place));
    }
}
