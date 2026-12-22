# Activity 2.2: One State at a Time

Week 4 · Friday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-2-2.html)

**Why we do this.** Menu, playing, paused, game over: a game is always in exactly one of these states. When you write this down clearly, many bugs never happen.

**It helps with:** *GamePlay Feature Mechanic Implementation*. It asks for a flowchart with states, transitions and events.

**You will make:** a game that changes between states, and the flowchart for it.

## Part A. Draw it (10 min)
1. Draw four circles: **Menu**, **Playing**, **Paused**, **Game Over**.
2. Draw every arrow that is allowed. Write the key on each arrow.
3. Can you go from Menu straight to Paused? Should you?
## Part B. Build it (25 min)
1. Follow the steps for your engine. There is one **TODO** in the code. It is for you.

<details><summary><b>Unity</b></summary>

1. Open *CoinGame*. On the object *Game*, switch off the script `GameLoop`.
2. Make a new script and put it on *Game*:

→ [`Unity/GameManager.cs`](./Unity/GameManager.cs)

3. Play. Try **Space**, **P** and **G**.
4. Do the **TODO**: with the key **R** the game goes back to the Menu, and the score is 0 again.

</details>

<details><summary><b>Unreal</b></summary>

1. In the Content Browser, choose **Blueprint > Enumeration**. Name it `E_GameState`. Add: Menu, Playing, Paused, GameOver, Victory.
2. In the **Level Blueprint**, add a variable `State` of the type `E_GameState`.
3. Right-click in the graph, choose **Add Custom Event**, and name it `ChangeState`. Give it an input `Next` of the type `E_GameState`. In the event: **Set State** = `Next`, then **Print String** with the name of the state.
4. Build the keys:

| Node | Setting |
|---|---|
| Keyboard event: Space Bar → Branch | `State` == Menu → `ChangeState` (Playing) |
| Keyboard event: P → Switch on E_GameState | Playing → `ChangeState` (Paused). Paused → `ChangeState` (Playing) |
| Keyboard event: G → Branch | `State` == Playing → `ChangeState` (GameOver) |

5. Your **TODO**: with the key **R** the game goes from GameOver back to Menu.

</details>

<details><summary><b>Godot</b></summary>

1. Open *CoinGame*. Remove the old script from the Label and rename the Label to *Game*.
2. Put this script on it:

→ [`Godot/game_manager.gd`](./Godot/game_manager.gd)

3. Press **F6**. Try **Space**, **P** and **G**.
4. Do the **TODO**: with the key **R** the game goes back to the menu, and the score is 0 again.

</details>

## Part C. Try to break it (10 min)
1. Press every key in every state. Does something happen that is **not** in your drawing?
2. If yes, decide which one is wrong: the code or the drawing. Fix it.
## Part D. Your idea (10 min)
1. Think of one more state for a game that you know: a shop, a dialogue, a boss fight. Add it to your **drawing**, with arrows.
## You are done when
- Your code and your drawing show the same states and the same arrows.
- The key R works.
- Your **POST** has the drawing and a short video.
## If something goes wrong
| Problem | Try this |
|---|---|
| The game starts and nothing moves | You are in the state Menu. Press **Space**. |
| Two texts are on top of each other | Switch off the script from last class. |
| Unity: *Instance is null* in another script | Is `GameManager` on an object in the scene? |
| Godot: nothing works after I pause | Copy the script again. The line with `PROCESS_MODE_ALWAYS` must be there. |

---

Created by Isac Artzi
