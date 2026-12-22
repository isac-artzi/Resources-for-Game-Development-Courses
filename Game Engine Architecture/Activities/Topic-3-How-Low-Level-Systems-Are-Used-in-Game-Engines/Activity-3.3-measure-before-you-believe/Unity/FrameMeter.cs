// FrameMeter.cs
// Put this on any GameObject. It measures the average AND the worst frame.
using UnityEngine;

public class FrameMeter : MonoBehaviour
{
    public float measureSeconds = 10f;

    float time, worst;
    int frames;
    string result = "Measuring...";

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        time += dt;
        frames++;
        if (dt > worst) worst = dt;
        if (time < measureSeconds) return;

        float mb = System.GC.GetTotalMemory(false) / 1024f / 1024f;
        result = "Average: " + (time / frames * 1000f).ToString("F2") + " ms" +
                 "\nWorst: " + (worst * 1000f).ToString("F2") + " ms" +
                 "\nC# memory: " + mb.ToString("F1") + " MB";
        Debug.Log(result);
        time = 0f; worst = 0f; frames = 0;       // start again
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(Screen.width - 330, 20, 320, 120), result);
    }
}
