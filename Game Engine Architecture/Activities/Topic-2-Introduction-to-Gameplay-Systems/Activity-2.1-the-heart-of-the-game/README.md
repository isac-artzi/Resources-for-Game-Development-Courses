# Activity 2.1: The Heart of the Game

Week 4 · Wednesday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-2-1.html)

**Why we do this.** Every game repeats three things, again and again: read the input, update the world, draw the picture. Today you see it with real numbers.

**It helps with:** *GamePlay Feature Mechanic Implementation*. Today you start the project that you will finish next week.

**You will make:** a screen that shows the game loop at work, and a table with three measurements.

> You build **one small game** in Topic 2. Each class adds a part, so keep this project.
## Part A. Show the loop (20 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Create a new **Universal 2D** project. Name it *CoinGame*.
2. Make an empty GameObject called *Game* and put this script on it:

→ [`Unity/GameLoop.cs`](./Unity/GameLoop.cs)

3. Press **Play**. Press **Space** to pause.

</details>

<details><summary><b>Unreal</b></summary>

1. Use your project from Topic 1, or make a new **Games > Blank** project called *CoinGame*.
2. Open the **Level Blueprint** and add three variables: `FrameCount` (Integer), `GameTime` (Float), `Paused` (Boolean).
3. Build this:

| Node | Setting |
|---|---|
| Keyboard event: Space Bar | → Set `Paused` to NOT `Paused` |
| Event Tick → Branch | Condition = NOT `Paused` |
| Set `FrameCount` | `FrameCount` + 1 |
| Set `GameTime` | `GameTime` + *Delta Seconds* |
| Print String | Append: "Frame ", `FrameCount`, "  Time ", `GameTime`. Duration = 0 |

4. Press **Play**. Open the console with the key next to 1, and type `stat fps`, then `stat unit`.

</details>

<details><summary><b>Godot</b></summary>

1. Create a new project called *CoinGame* and make a 2D scene.
2. Add a **Label**. Put this script on it:

→ [`Godot/game_loop.gd`](./Godot/game_loop.gd)

3. Press **F6**. Press **Space** to pause.

</details>

## Part B. Find the three parts (10 min)
1. In your script or Blueprint, mark the three parts: **input**, **update**, **render**.
2. Pause the game. Which numbers stop? Which numbers still change? Why?
## Part C. Measure (20 min)
1. Watch *ms per frame* for ten seconds in each of these situations, and write down a typical number.

| Situation | ms per frame | FPS |
|---|---|---|
| Small game window | | |
| Full screen | | |
| Full screen, with 20 other browser tabs open | | |

2. A game with 60 FPS has 16.7 ms for one frame. How much of this time does your empty game use?
3. Try the simulator in the [lecture notes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/topic-2.html#s1). How many AI characters fit into one frame?
## You are done when
- Your numbers run, stop, and run again when you press Space.
- Your **POST** has a screenshot, the table, and one sentence: *Pause stops ... but not ... because ...*
## If something goes wrong
| Problem | Try this |
|---|---|
| FPS never goes over 60 or 120 | Your screen has a limit (V-Sync). That is normal. Look at the ms number. |
| Unity: I see no text | Is the script on an object in the scene? Did you press **Play**? |
| Unreal: the text runs down the screen | Set the **Duration** of Print String to 0. |
| Godot: Space does nothing | Click once inside the game window. |

---

Created by Isac Artzi
