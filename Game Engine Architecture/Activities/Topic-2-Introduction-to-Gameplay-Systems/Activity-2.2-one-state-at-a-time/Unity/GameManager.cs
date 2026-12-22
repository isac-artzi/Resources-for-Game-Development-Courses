// GameManager.cs
// Put this on the "Game" object. Remove or disable GameLoop.cs first.
// The game is always in exactly ONE state.
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public enum GameState { Menu, Playing, Paused, GameOver, Victory }

    public static GameManager Instance;          // other scripts can find the manager here
    public GameState state = GameState.Menu;
    public int score = 0;
    public int scoreToWin = 5;

    void Awake() { Instance = this; }
    void Start() { ChangeState(GameState.Menu); }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        switch (state)
        {
            case GameState.Menu:
                if (k.spaceKey.wasPressedThisFrame) ChangeState(GameState.Playing);
                break;

            case GameState.Playing:
                if (k.pKey.wasPressedThisFrame) ChangeState(GameState.Paused);
                if (k.gKey.wasPressedThisFrame) ChangeState(GameState.GameOver);  // test key
                break;

            case GameState.Paused:
                if (k.pKey.wasPressedThisFrame) ChangeState(GameState.Playing);
                break;

            case GameState.GameOver:
            case GameState.Victory:
                // TODO (you): go back to the Menu when the player presses R
                break;
        }
    }

    // Every change goes through this one function.
    public void ChangeState(GameState next)
    {
        Debug.Log(state + " -> " + next);
        state = next;
        Time.timeScale = (state == GameState.Playing) ? 1f : 0f;   // 0 stops the game world
    }

    public void AddScore(int points)
    {
        score += points;
        if (score >= scoreToWin) ChangeState(GameState.Victory);
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(20, 20, 600, 80), state + "   Score: " + score +
            "\nSpace = start   P = pause   G = test game over");
    }
}
