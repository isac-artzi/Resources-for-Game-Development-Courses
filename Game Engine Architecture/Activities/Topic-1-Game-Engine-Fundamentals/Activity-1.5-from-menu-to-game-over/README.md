# Activity 1.5: From Menu to Game Over

Week 3 · Wednesday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-5.html)

**Why we do this.** A game is not only the level. It has a start, a middle and an end. The engine should not know your rules, and your rules should not care how the engine draws.

**It helps with:** *Explain the importance of separating game and system components* in your report.

**You will make:** a game flow with three scenes and buttons, and a flowchart of it.

## Part A. Draw the flow first (10 min)
1. Draw three boxes: **Menu**, **Game**, **Game Over**.
2. Draw arrows between them. Write on every arrow what the player does, for example "clicks Start".
3. Is there a box that you cannot leave? Then an arrow is missing.
## Part B. Build it (30 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Make three scenes with **File > New Scene** and save them as `Menu`, `Game` and `GameOver`.
2. Open **File > Build Profiles**, choose **Scene List**, and add all three. *Menu* must be number 0.
3. In every scene, make an empty GameObject called *Scenes* and put this script on it:

→ [`Unity/SceneChanger.cs`](./Unity/SceneChanger.cs)

4. In every scene, choose **GameObject > UI (Canvas) > Button - TextMeshPro**. If Unity asks, click **Import TMP Essentials**.
5. Select the button. Under **On Click ()**, press **+**, drag *Scenes* into the slot, choose **SceneChanger > LoadScene (string)**, and type the name of the next scene.

</details>

<details><summary><b>Unreal</b></summary>

1. Make three levels with **File > New Level > Basic** and save them as `Menu`, `Game` and `GameOver`.
2. In the Content Browser, choose **User Interface > Widget Blueprint > User Widget**. Name it `WBP_Menu`. Add a **Canvas Panel**, then a **Button** with a **Text** inside it.
3. Select the button, and click **+** next to **On Clicked**. Connect it to **Open Level (by Name)**, Level Name = `Game`.
4. Open the **Level Blueprint** of *Menu* and build: **Event BeginPlay** → **Create Widget** (`WBP_Menu`) → **Add to Viewport**. Then **Get Player Controller** → **Set Show Mouse Cursor** (on).
5. Do the same for the other two levels, with one widget each.

</details>

<details><summary><b>Godot</b></summary>

1. Make three scenes and save them as `menu.tscn`, `game.tscn` and `game_over.tscn`. For the menu, use **User Interface** as the root.
2. In every scene, add a **Label** with the name of the scene, and a **Button**.
3. Put this script on every button:

→ [`Godot/scene_changer.gd`](./Godot/scene_changer.gd)

4. Select each button. In the Inspector, choose the **Next Scene**.
5. Open **Project > Project Settings > Run** and set `menu.tscn` as the **Main Scene**. Press **F5**.

</details>

## Part C. Engine or game? (15 min)
1. Make two columns: **The engine does this** and **We do this**.
2. Put these into the columns: draws the button · decides that Start opens the game · loads the scene · plays the sound · knows how many lives you have · finds out that the mouse was clicked.
3. Talk about it: You want to move your game to another engine. Which column can you keep?
## You are done when
- You can go from Menu to Game to Game Over and back to the Menu without stopping the game.
- Your **POST** has the flowchart, a short video, and your two columns.
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: *Scene couldn't be loaded* | The scene is missing in **Build Profiles > Scene List**, or the name has a typing mistake. |
| Unity: the button does nothing | Does the scene have an **EventSystem**? Unity makes it with the first button. |
| Unreal: I cannot click | Use **Set Show Mouse Cursor**. Is the widget added to the viewport? |
| Godot: *Choose a scene in the Inspector first* | Select the button and fill the slot **Next Scene**. |

---

Created by Isac Artzi
