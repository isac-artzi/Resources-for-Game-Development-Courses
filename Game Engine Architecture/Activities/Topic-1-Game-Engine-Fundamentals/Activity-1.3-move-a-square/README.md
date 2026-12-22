# Activity 1.3: Move a Square

Week 2 · Wednesday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-3.html)

**Why we do this.** This is the smallest possible game: press a key, and something moves. In these few lines you already see input, update and render.

**It helps with:** the part of your report about 2D engines, and every prototype after it.

**You will make:** a square that you can move, and a small table about two engines.

## Part A. Make a 2D scene (15 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Create a new project with the template **Universal 2D**.
2. Choose **GameObject > 2D Object > Sprites > Square**. Rename it *Player*.
3. In the Project window, right-click and choose **Create > Scripting > MonoBehaviour Script**. Name it exactly `Mover2D`.
4. Open the script, delete everything, and paste this code. Save.

→ [`Unity/Mover2D.cs`](./Unity/Mover2D.cs)

5. Drag the script onto *Player*. Press **Play**, click inside the game window, and use the arrow keys.

</details>

<details><summary><b>Unreal</b></summary>

Unreal is made for 3D, so we look at a 3D world **from above**. That is an answer for your table, too!

1. Create a project: **Games > Blank**, **Blueprint**.
2. In the Content Browser, right-click and choose **Blueprint Class > Actor**. Name it `BP_Player`. Open it, click **Add > Cube**, then **Compile** and **Save**.
3. Open the **Event Graph** and build this. It is one row of nodes for one key:

| Node | Setting |
|---|---|
| Event Tick | gives you *Delta Seconds* |
| Get Player Controller → Is Input Key Down | Key = `D` |
| Branch | Condition = the answer from *Is Input Key Down* |
| Add Actor World Offset | Delta Location Y = 500 × *Delta Seconds* |

4. Copy the last three nodes for the key `A` (Y = −500), `W` (X = 500) and `S` (X = −500). Connect every Branch: use a **Sequence** node after Event Tick.
5. Drag `BP_Player` into the level. Add a **Camera Actor** high above it that looks down (Pitch −90). In the camera's Details, set **Auto Activate for Player** to **Player 0**. Press **Play**.

</details>

<details><summary><b>Godot</b></summary>

1. Create a new project. Click **2D Scene**.
2. With the root node selected, press **Ctrl+A** (Mac: **Cmd+A**), and add a **Sprite2D**. Drag the file `icon.svg` from the FileSystem into its **Texture** slot.
3. Drag the sprite to the middle of the blue frame. The blue frame is the game window.
4. Right-click the Sprite2D and choose **Attach Script**. Name it `mover_2d.gd`, delete everything, and paste this code. Save.

→ [`Godot/mover_2d.gd`](./Godot/mover_2d.gd)

5. Press **F6** to run this scene. Use the arrow keys.

</details>

## Part B. Play with numbers (15 min)
1. Make your square very fast. Then very slow. Which number feels good?
2. Find the line that uses *delta time*. What happens when you remove it? Try it, look, and put it back.
3. Give the square a background and one wall. It does not need to stop at the wall yet.
## Part C. Look at a second engine (20 min)
1. Sit with a person who used a **different** engine. Show each other your scenes.
2. Fill in this table together.

| Question | Engine 1 | Engine 2 |
|---|---|---|
| What is one thing in the scene called? | | |
| Where is the point (0, 0)? | | |
| Does y grow up or down? | | |
| Which language did you use? | | |
| How many clicks to add a square? | | |
## You are done when
- Your square moves.
- A short video or a screenshot, and the table, are in the **POST** column.
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: *The name of the class does not match* | The file name must be the same as the class name: `Mover2D`. |
| Unity: *InvalidOperationException ... Input System* | You copied older code from the internet. Use the code on this page. |
| Unity: *InputSystem does not exist* | **Window > Package Manager > Unity Registry**, install **Input System**, and restart. |
| Unreal: nothing moves | Did you click inside the game window? Is every Branch connected with a white line? |
| Godot: the sprite moves the wrong way | In Godot 2D, y grows **down**. That is correct. |
| Nothing happens in any engine | Read the first red line in the Console or Output window. |

---

Created by Isac Artzi
