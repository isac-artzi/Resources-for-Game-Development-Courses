# Activity 5.3: Give Players a Choice

Week 10, Tuesday · about 55 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-5-3.html)

**Why we do this.** People are different. One person can walk for an hour, another feels sick after a minute. Good VR games let the player choose.

**It helps with:** *Movement Mechanics*. The rubric asks for movement options **and** comfort settings.

**You will make:** a settings board with six buttons.

## Part A. Add the board (10 min)

1. Choose **Elaria Kit > Topic 5 > Add Movement Settings Board**. It appears near the start.
2. Press Play and click the buttons. Watch the text on the board change.

| Button | What it does |
|---|---|
| TELEPORT | only teleport |
| WALK | only walk |
| BOTH | teleport and walk |
| SLOWER, FASTER | 0.5 meters per second less or more |
| TURN | 30, 45 or 90 degrees |

## Part B. Your best start (10 min)

1. Click **Movement Settings**. Set **Speed** and **Turn Degrees** to the numbers from last class.
2. Which way of moving should be on when the game begins? Most games start with the most comfortable one.
3. Change the words on the buttons if yours are clearer.

## Part C. Read the script (10 min)

1. Open **MoveSettings**. Find `TeleportOnly` and `WalkOnly`.
2. Each one sets two values to *true* or *false*. That type is called a **bool**.
3. Find `Faster`. What does `Mathf.Min(4f, ...)` do? Hint: press FASTER ten times.

**Check:** you can explain to a teammate why the speed never goes above 4.

## Part D. Can everyone use it? (20 min)

1. Build and run. Try the board standing up, then sitting down.
2. Try to play the whole game with **one hand** only.
3. Try it with the sound off.
4. Write down everything that does not work. Fix one thing now.

## You are done when

- A video is in the **POST** column. You change the way of moving and then use it.
- You wrote: *"When the game starts, players ... because ..."*

## If something goes wrong

| Problem | Try this |
|---|---|
| The board changes but the player does not | You need the VR player from Unity's template. Build the scene again in the right project. |
| I cannot reach the board when I sit | Move it lower. A height of 1.1 to 1.3 meters works for most people. |
| Teleport is off but I still see the line | Unity still draws the line, but you cannot land. That is all right. |

---

Created by Isac Artzi
