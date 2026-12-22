# Activity 6.3: Sounds That Answer

Week 12, Tuesday · about 55 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-6-3.html)

**Why we do this.** When you press a real button, you hear and feel it. Without an answer, players press again and again and think that the game is broken.

**It helps with:** *Sound Design*. It asks for sound effects.

**You will make:** a sound and a vibration for every important action.

## Part A. Turn it on (10 min)

1. Choose **Elaria Kit > Topic 6 > Add Sound Effects**.
2. Press Play. Press a button, collect a piece, open the door.
3. Build and run. In the headset the controller also **vibrates** a little.

## Part B. What does each sound say? (20 min)

1. Make this list for your game:

| Action | What should the sound say? | Your sound |
|---|---|---|
| Collect a piece | "Well done!" | |
| Press a button | "I heard you." | |
| Wrong stone | "Not this one." | |
| Door opens | "Something big has changed." | |

2. Find or record better sounds for two of them. Your phone can record a stone, a key or a wooden door.
3. Drag each sound into the **Sound** box of the object.

**Check:** a classmate hears the sounds without the picture and guesses what happened.

## Part C. A sound for a mistake (15 min)

1. Open the script **StonePuzzle**. Find the part after `else`. It runs when the stone is wrong.
2. At the top, under `public Color wrongColor`, add this line:

```
public AudioClip wrongSound;
```

3. Under `PaintAll(wrongColor);` add this line:

```
if (wrongSound != null) AudioSource.PlayClipAtPoint(wrongSound, transform.position);
```

4. Save. Click *Stone Puzzle* and drag a sound into the new **Wrong Sound** box.

**Check:** you hear your sound when you press the wrong stone. You just changed a script by yourself.

## Part D. Not too much (10 min)

1. Play your whole game. Is there a sound that annoys you after five minutes?
2. Make it quieter, shorter, or take it away. Silence is also a sound.

## You are done when

- A video with sound is in the **POST** column: collect, press, wrong stone, door.
- Your list from Part B is under it.

## If something goes wrong

| Problem | Try this |
|---|---|
| Red error after I changed the script | Compare every sign. Most often a `;` or a `"` is missing. Press Ctrl/Cmd + Z to go back. |
| No new box in the Inspector | Save the script, go back to Unity, and wait. |
| The sound is very quiet | You are far away from the object, or the file itself is quiet. |
| No vibration | It works only in the headset, not on the laptop. |

---

Created by Isac Artzi
