# Activity 1.4: Into 3D, or Health and Damage

Week 2 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-4.html)

**Why we do this.** Today you choose what helps you most. Path 1 shows how 2D and 3D differ. Path 2 trains how a programmer thinks.

**It helps with:** Path 1 helps with *Differentiate between 2D and 3D engine architectures*. Path 2 helps with your first prototype in Topic 2.

**You will make:** a small 3D scene, or a health system.

> **Choose one path.** Is code new for you? Take **Path 2**. Do you feel fine with last class? Take **Path 1**. If your team has time, do both.
## Path 1. Into 3D (50 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Create a new project with the template **Universal 3D**.
2. Add a floor: **GameObject > 3D Object > Plane**. Add a player: **3D Object > Cube**, position (0, 0.5, 0).
3. Make a script `Mover3D`, paste this code, and drag it onto the cube.

→ [`Unity/Mover3D.cs`](./Unity/Mover3D.cs)

4. Move the **Main Camera** up and back, for example (0, 6, −8), and turn it down (rotation x = 35).
5. Press **Play**.

</details>

<details><summary><b>Unreal</b></summary>

1. Use your project from last class. Unreal was 3D the whole time!
2. Put your camera behind the cube and a little higher, for example Pitch −30.
3. Open `BP_Player`. Add a second shape, for example a **Cone** on top, so you see where the front is.
4. Add a floor and three more shapes from **Place Actors > Shapes**.
5. Add one **Point Light** and give it a color. Press **Play**.

</details>

<details><summary><b>Godot</b></summary>

1. Click **3D Scene**. Add a **MeshInstance3D**. In **Mesh**, choose **New BoxMesh**. This is your player.
2. Add a second **MeshInstance3D** with a **New PlaneMesh**, size 20 × 20. Move it down to y = −0.5. This is the floor.
3. Add a **Camera3D** at (0, 5, 8), rotation x = −30, and a **DirectionalLight3D**, rotation x = −60.
4. Put this script on the box:

→ [`Godot/mover_3d.gd`](./Godot/mover_3d.gd)

5. Press **F6**.

</details>


2. Look at the colored arrows of your object. Which color is up? Which letter is it?
3. Fill in the table for your engine, and for one other engine. Ask another team!

| Question | My engine | Another engine |
|---|---|---|
| Which axis is up in 3D? | | |
| Which way is forward? | | |
| One unit is how long? | | |
| Can I put 2D things into a 3D scene? | | |
## Path 2. Health and damage (50 min)
Think first, then type. That is how professional programmers work.

1. **Say it in words.** Finish these sentences: *The player starts with 100 health. When the player touches a red zone, ... When health is 0, ...*
2. **Draw it.** Use boxes for actions and a diamond for a question, for example "health = 0?".
3. **Write pseudo-code.** No engine words. Example: `WHEN player touches zone: take 10 from health`.
4. **Now build it** in your engine.

<details><summary><b>Unity</b></summary>

1. Start with your 2D project from last class. The player has `Mover2D`.
2. On the player, add a **Box Collider 2D** and a **Rigidbody 2D**. Set **Gravity Scale** to 0.
3. Add this script to the player:

→ [`Unity/PlayerHealth.cs`](./Unity/PlayerHealth.cs)

4. Make a red Square. Add a **Box Collider 2D**, check **Is Trigger**, and add this script:

→ [`Unity/DamageZone.cs`](./Unity/DamageZone.cs)

</details>

<details><summary><b>Unreal</b></summary>

1. In `BP_Player`, add a variable `Health` (Integer), default value 100.
2. Make a new Actor Blueprint `BP_DamageZone`. Add a **Box Collision** and a flat red Cube. Set the cube's collision to **No Collision**.
3. Click the Box Collision and add the event **On Component Begin Overlap**. Then build:

| Node | Setting |
|---|---|
| On Component Begin Overlap | gives you *Other Actor* |
| Cast To BP_Player | Object = *Other Actor* |
| Set Health | *Health* − 10 |
| Print String | the new *Health* |
| Branch | *Health* <= 0 |
| Print String (True) | "GAME OVER" |

4. In `BP_Player`, click the Cube and check **Generate Overlap Events**.

</details>

<details><summary><b>Godot</b></summary>

1. Make a new 2D scene. Add an **Area2D** called *Player*. Give it two children: a **Sprite2D** with `icon.svg`, and a **CollisionShape2D** with a **New RectangleShape2D** that is as big as the picture.
2. Put this script on *Player*:

→ [`Godot/player_health.gd`](./Godot/player_health.gd)

3. Add a second **Area2D** called *Zone*, also with a Sprite2D and a CollisionShape2D. Make it red with **Modulate**.
4. Select *Zone*, open the **Node** panel next to the Inspector, click **Groups**, and add the group `damage`.

</details>

## You are done when
- Path 1: your 3D scene runs, and the table is full.
- Path 2: health goes down by 10 every time, and "GAME OVER" appears.
- Your **POST** has two screenshots. For Path 2, add a photo of your drawing and the pseudo-code.
## If something goes wrong
| Problem | Try this |
|---|---|
| Everything is black in 3D | You need a light. Also check that the camera looks at your object. |
| The player falls out of the world (Unity) | Set **Gravity Scale** to 0 on the Rigidbody 2D. |
| Nothing happens when I touch the zone | Both things need a collision shape. In Unity the zone needs **Is Trigger**, and the player needs a Rigidbody 2D. |
| Godot: no message | Is the zone in the group `damage`? The spelling must be the same. |
| Health falls very fast | The damage must run when you **enter** the zone, not on every frame. |

---

Created by Isac Artzi
