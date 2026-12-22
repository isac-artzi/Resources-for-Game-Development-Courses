// FinishPlace.cs - the end of the game. It checks if the player has all pieces and shows the ending.
// It also measures the playing time, which is useful for your playtest notes.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPlace : MonoBehaviour
{
    public QuestLog quest;
    public TextMesh sign;
    public float distance = 1.5f;

    [TextArea(1, 3)] public string notYet = "Something is missing.\nFind all the pieces first.";
    [TextArea(1, 4)] public string ending = "Elaria is in balance again.\nThank you, traveler!";

    [Tooltip("Optional sound for the ending.")]
    public AudioClip sound;

    bool finished;

    void Update()
    {
        if (finished || quest == null || sign == null || Player.Head == null) return;

        bool here = Player.DistanceTo(transform.position) <= distance;
        if (!here) { sign.text = "The altar waits."; return; }
        if (!quest.Complete) { sign.text = notYet; return; }

        finished = true;
        int seconds = Mathf.RoundToInt(Time.timeSinceLevelLoad);
        sign.text = ending + "\nTime: " + seconds / 60 + " min " + seconds % 60 + " s";
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
    }

    // Call this from a button to play again.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
