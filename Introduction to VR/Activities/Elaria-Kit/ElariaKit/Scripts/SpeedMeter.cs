// SpeedMeter.cs - shows how many pictures per second (FPS) your game draws.
// On a Quest you want 72 or more, all the time.
// "Average" is the number to write in your report. Stand still for ten seconds before you read it.
// Created by Isac Artzi

using UnityEngine;

public class SpeedMeter : MonoBehaviour
{
    public TextMesh display;

    float[] frameTimes = new float[720];   // about ten seconds at 72 FPS
    int next, filled;
    float refresh;

    void Update()
    {
        frameTimes[next] = Time.unscaledDeltaTime;
        next = (next + 1) % frameTimes.Length;
        filled = Mathf.Min(filled + 1, frameTimes.Length);

        refresh -= Time.unscaledDeltaTime;
        if (refresh > 0f || display == null) return;
        refresh = 0.5f;   // change the text twice a second, so it can be read

        float total = 0f, slowest = 0f;
        for (int i = 0; i < filled; i++)
        {
            total += frameTimes[i];
            slowest = Mathf.Max(slowest, frameTimes[i]);
        }
        float average = filled / total;
        display.text = "Average: " + average.ToString("F0") + " FPS\nSlowest: " + (1f / slowest).ToString("F0") + " FPS";
        display.color = average >= 70f ? new Color(0.4f, 1f, 0.5f) : average >= 60f ? Color.yellow : new Color(1f, 0.45f, 0.4f);
    }
}
