// GameLoop.cs
// Put this on an empty GameObject called "Game".
// It shows the three parts of the game loop: input, update, render.
using UnityEngine;
using UnityEngine.InputSystem;

public class GameLoop : MonoBehaviour
{
    int frameCount = 0;
    float gameTime = 0f;
    bool paused = false;

    void Update()
    {
        // ---- 1. INPUT ----
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            paused = !paused;

        // ---- 2. UPDATE ----
        if (!paused)
        {
            frameCount++;
            gameTime += Time.deltaTime;
        }
    }

    // ---- 3. RENDER ---- (text on the screen, no Canvas needed)
    void OnGUI()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(20, 20, 500, 200),
            "Frame: " + frameCount +
            "\nGame time: " + gameTime.ToString("F1") + " s" +
            "\nThis frame: " + ms.ToString("F1") + " ms" +
            "\nFPS: " + (1000f / Mathf.Max(ms, 0.01f)).ToString("F0") +
            "\n" + (paused ? "PAUSED" : "RUNNING") + "  (Space)");
    }
}
