// GuideTalk.cs - the guide says one line at a time. The player presses Next to go on.
// Type your own lines in the Inspector. Short lines are best: about 12 words.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.Events;

public class GuideTalk : MonoBehaviour
{
    [TextArea(1, 3)]
    public string[] lines =
    {
        "Welcome, traveler. Elaria has lost its balance.",
        "Find the three pieces of the artifact.",
        "The first one is close. Look behind the trees."
    };

    public TextMesh words;
    [Tooltip("The speech panel. It is hidden when the player is far away.")]
    public GameObject panel;
    public float talkDistance = 3f;

    [Tooltip("What should happen after the last line?")]
    public UnityEvent onFinished = new UnityEvent();

    int current;
    bool finished;

    void Start() { Show(); }

    void Update()
    {
        if (panel == null || Player.Head == null) return;
        bool near = Player.DistanceTo(transform.position) <= talkDistance;
        if (panel.activeSelf != near) panel.SetActive(near);

        if (near)
        {
            // Turn the panel so the player can read it.
            Vector3 away = panel.transform.position - Player.Position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.01f) panel.transform.rotation = Quaternion.LookRotation(away);
        }
    }

    public void Next()
    {
        if (current < lines.Length - 1)
        {
            current++;
            Show();
        }
        else if (!finished)
        {
            finished = true;
            onFinished.Invoke();
        }
    }

    void Show()
    {
        if (words != null && lines.Length > 0) words.text = Wrap(lines[current], 26);
    }

    // Breaks a long line into short ones, so it fits on the panel.
    static string Wrap(string text, int width)
    {
        string result = "";
        int length = 0;
        foreach (string word in text.Split(' '))
        {
            if (length > 0 && length + word.Length > width) { result += "\n"; length = 0; }
            else if (length > 0) { result += " "; length++; }
            result += word;
            length += word.Length;
        }
        return result;
    }
}
