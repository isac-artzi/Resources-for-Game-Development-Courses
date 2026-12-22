// EnemyFactory.cs
// FACTORY PATTERN: this is the only place that knows how to build an enemy.
// A new enemy type = one new line here. Nothing else changes.
using UnityEngine;

public enum EnemyType { Grunt, Runner, Boss }

public class EnemyFactory : MonoBehaviour
{
    public Enemy enemyPrefab;                   // one simple prefab with the Enemy script

    public Enemy Create(EnemyType type, Vector3 position)
    {
        Enemy e = Instantiate(enemyPrefab, position, Quaternion.identity);
        e.name = type.ToString();
        switch (type)
        {
            case EnemyType.Grunt:  Setup(e, 10, 1, 1.0f); break;
            case EnemyType.Runner: Setup(e, 5, 2, 0.6f);  break;
            case EnemyType.Boss:   Setup(e, 50, 10, 2.5f); break;
            // TODO (you): add your own enemy type
        }
        return e;
    }

    void Setup(Enemy e, int health, int points, float size)
    {
        e.health = health;
        e.points = points;
        e.transform.localScale = Vector3.one * size;
    }
}
