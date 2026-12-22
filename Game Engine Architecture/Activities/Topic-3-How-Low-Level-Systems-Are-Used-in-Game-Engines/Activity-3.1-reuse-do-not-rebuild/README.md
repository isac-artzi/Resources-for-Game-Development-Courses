# Activity 3.1: Reuse, Do Not Rebuild

Week 6 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-1.html)

**Why we do this.** When a game makes and destroys hundreds of things, the computer spends time on cleaning up. An object pool keeps finished things on a shelf and uses them again.

**It helps with:** *Explore Memory Management in Game Engines*, Part 2, step 3: the object pool.

**You will make:** a bullet spawner that works in two ways, with a pool and without a pool.

> One bullet works for **both** ways. You only change one slot. So the comparison is fair, and nothing can get mixed up.
## Part A. The bullet (15 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Create a **Universal 3D** project called *PoolLab*.
2. Add a small **Sphere** (scale 0.3). Remove its **Sphere Collider**. We do not need it.
3. Put this script on the sphere:

→ [`Unity/Bullet.cs`](./Unity/Bullet.cs)

4. Drag the sphere from the Hierarchy into the Project window. It is now a **prefab**. Then **delete** the sphere in the Hierarchy.

</details>

<details><summary><b>Unreal</b></summary>

1. In a **Blank** project, make an Actor Blueprint `BP_Bullet`. Add a small **Sphere** and a **Projectile Movement** component (Initial Speed 1000, Max Speed 1000, Projectile Gravity Scale 0).
2. Add a variable `UsePool` (Boolean). Check **Instance Editable** and **Expose on Spawn**.
3. Add a **Custom Event** called `Finished`. In the event: **Branch** on `UsePool`. *False* → **Destroy Actor**. *True* → `Sleep`.
4. Add a function `Sleep`: **Set Actor Hidden In Game** (on) → **Deactivate** (Projectile Movement).
5. Add a function `Wake`: **Set Actor Hidden In Game** (off) → **Set Velocity** (Projectile Movement) = *Get Actor Forward Vector* × 1000 → **Activate** (Projectile Movement, Reset on) → **Set Timer by Function Name** (`Finished`, 3 seconds).

</details>

<details><summary><b>Godot</b></summary>

1. Make a new scene with a **Node2D** as the root. Add a **Sprite2D** with `icon.svg`, scale 0.15.
2. Put this script on the **root**:

→ [`Godot/bullet.gd`](./Godot/bullet.gd)

3. Save the scene as `bullet.tscn`.

</details>

## Part B. The spawner, without a pool (15 min)
1. Build the spawner. Leave the slot *Pool* empty.

<details><summary><b>Unity</b></summary>

1. Make an empty GameObject called *Spawner*. Put this script on it, and drag the bullet prefab into **Bullet Prefab**:

→ [`Unity/BulletSpawner.cs`](./Unity/BulletSpawner.cs)

2. Your project does not know `BulletPool` yet, so Unity shows an error. Add the script from Part C now. You do not need to use it yet.
3. Press **Play**. Watch the Hierarchy: bullets come and go.

</details>

<details><summary><b>Unreal</b></summary>

1. In the **Level Blueprint**: **Event BeginPlay** → **Set Timer by Event** (0.05 seconds, Looping).
2. The timer event does this: **Spawn Actor from Class** (`BP_Bullet`, `UsePool` = off) → call `Wake` on the new bullet.
3. Press **Play**. Watch the Outliner: bullets come and go.

</details>

<details><summary><b>Godot</b></summary>

1. Make a new 2D scene. Add a **Node2D** called *Spawner* on the left side of the blue frame.
2. Put this script on it, and drag `bullet.tscn` into **Bullet Scene**:

→ [`Godot/bullet_spawner.gd`](./Godot/bullet_spawner.gd)

3. Press **F6**. While the game runs, click **Remote** above the scene tree. Bullets come and go.

</details>

## Part C. The pool (20 min)
1. Add the pool, and connect it.

<details><summary><b>Unity</b></summary>

1. Make an empty GameObject called *Pool*. Put this script on it, and drag the **same** bullet prefab into its slot:

→ [`Unity/BulletPool.cs`](./Unity/BulletPool.cs)

2. Select *Spawner* and drag *Pool* into the slot **Pool**. Press **Play**.
3. Look at **Created** on the *Pool* object. Does it go up?

</details>

<details><summary><b>Unreal</b></summary>

1. In the Level Blueprint, add a variable `Shelf`: an **Array** of `BP_Bullet`.
2. In **Event BeginPlay**, before the timer: **For Loop** (0 to 99) → **Spawn Actor from Class** (`BP_Bullet`, `UsePool` = on) → `Sleep` → **Add** to `Shelf`.
3. Add a variable `Next` (Integer). Change the timer event: **Get** (`Shelf`, `Next`) → **Set Actor Location** (your start point) → `Wake`. Then set `Next` = (`Next` + 1) **%** 100.
4. This is a **ring**: after bullet 99 comes bullet 0 again. It works because 100 bullets last 5 seconds, and one bullet lives only 3 seconds.

</details>

<details><summary><b>Godot</b></summary>

1. Add a **Node** called *Pool*. Drag it **above** *Spawner* in the scene tree.
2. Put this script on it, and drag the **same** `bullet.tscn` into its slot:

→ [`Godot/bullet_pool.gd`](./Godot/bullet_pool.gd)

3. Select *Spawner* and choose *Pool* in the slot **Pool**. Press **F6**.
4. Look at the **Remote** tree again. Do new bullets appear?

</details>


2. Change the start size to 10. What does the warning say? How many bullets do you really need? (Bullets per second × lifetime.)
## Part D. Explain it (10 min)
1. Find the line that **resets** the bullet. Remove it, play, and look. What goes wrong? Put it back.
## You are done when
- You can switch between the two ways with one slot (Unreal: one Boolean and the ring).
- Your **POST** has one screenshot of each way, and one sentence: *With the pool, the number of bullets that we create is ...*
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: I cannot drag the prefab into the slot | The prefab has no `Bullet` script. Open the prefab and add it. |
| No bullets with the pool | Is the prefab in the slot of the **Pool** object too? It has its own slot. |
| Bullets appear only for a moment | The age is not reset. Look at the line `age = 0`. |
| Unity: bullets fly out of the picture | Turn the Spawner. Bullets fly along its blue arrow. |
| Godot: *Pool is empty* at the start | *Pool* must be **above** *Spawner* in the scene tree. |

---

Created by Isac Artzi
