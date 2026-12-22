// ScoreBoard.cs
// OBSERVER PATTERN, the part that listens.
using UnityEngine;

public class ScoreBoard : MonoBehaviour
{
    int score = 0;

    void OnEnable()  { Enemy.Died += OnEnemyDied; }    // subscribe
    void OnDisable() { Enemy.Died -= OnEnemyDied; }    // always unsubscribe

    void OnEnemyDied(Enemy e)
    {
        score += e.points;
        Debug.Log(e.name + " died. Score: " + score);
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 400, 50), "Score: " + score);
    }
}
